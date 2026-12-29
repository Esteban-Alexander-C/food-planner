# Contrato de API REST — SmartMeal Planner

Especificación de rutas, métodos HTTP, entradas y salidas para desacoplar el frontend (React + TypeScript) del backend (ASP.NET Core).

---

## 1. Miembros de la casa (`/api/members`)
CRUD básico para gestionar a las personas de la casa y sus objetivos nutricionales.

- **`GET /api/members`** — Devuelve la lista de miembros registrados.
- **`POST /api/members`** — Crea un miembro nuevo.
  - **Body:**
    ```json
    {
      "name": "Esteban",
      "goal": "Surplus",
      "dietaryNotes": "Come de todo"
    }
    ```
  - *Valores válidos para `goal`:* `"Surplus"` | `"Deficit"` | `"Maintenance"`
- **`PUT /api/members/{id}`** — Actualiza el objetivo o las notas de un miembro.
- **`DELETE /api/members/{id}`** — Elimina un miembro.

---

## 2. Planes de comida (`/api/meal-plans`)
Gestión y generación de menús semanales con base común y raciones ajustadas mediante IA.

- **`GET /api/meal-plans/latest`** — Devuelve el último menú semanal generado junto con sus comidas (`Meals`) y su lista de la compra.
- **`POST /api/meal-plans/generate`** — Genera un nuevo menú semanal utilizando la IA.
  - **Body (opcional):**
    ```json
    {
      "weekStartDate": "2027-01-04",
      "mealsPerDay": 2
    }
    ```
  - **Comportamiento interno:**
    1. Lee `HouseholdMembers` y el historial reciente de `MealFeedback` desde SQL.
    2. Construye el prompt y llama a la API del LLM.
    3. Persiste el `MealPlan`, las `Meals` y los `ShoppingListItems` generados.
    4. Devuelve el plan creado.
  - *Nota:* Se usa `POST` porque crea un recurso nuevo y consume cuota/tokens de IA.

---

## 3. Feedback de platos (`/api/feedback`)
Memoria del sistema para mejorar la relevancia de futuros menús.

- **`POST /api/feedback`** — Registra la valoración de un plato.
  - **Body:**
    ```json
    {
      "dishName": "Pollo al horno con verduras",
      "rating": "Like",
      "comment": "Rápido y rico"
    }
    ```
  - *Valores válidos para `rating`:* `"Like"` | `"Dislike"` | `"TooHard"`
- **`GET /api/feedback`** — Lista el historial de valoraciones.

---

## 4. Lista de la compra (`/api/shopping-list`)
Gestión de ingredientes semanales y su cruce con la caché de precios.

- **`GET /api/shopping-list/{mealPlanId}`** — Devuelve los ingredientes de esa semana junto con su precio cacheado (si existe en `IngredientsCache`).
- **`PATCH /api/shopping-list/items/{id}/toggle`** — Marca o desmarca un ingrediente como comprado (`isChecked`).
  - *Nota:* Se usa `PATCH` porque modifica un único campo parcial del recurso.

---

## 5. Precios y Superfudis (`/api/prices`)
Capa de protección y caché para respetar los límites de Superfudis (máximo 10 productos por petición y 3 peticiones por minuto e IP).

- **`POST /api/prices/compare-batch`** — Actualiza y devuelve precios consultando Superfudis por lotes.
  - **Body:**
    ```json
    {
      "ingredientNames": ["pechuga de pollo", "arroz basmati", "huevos"]
    }
    ```
  - **Validación:** Máximo **10 elementos**. Si se envían más, el backend responde `400 Bad Request`.
  - **Comportamiento interno:**
    1. Comprueba en `IngredientsCache` qué ingredientes se actualizaron hace menos de 7 días.
    2. Llama a Superfudis **únicamente** con los ingredientes que faltan o están caducados.
    3. Guarda/actualiza los nuevos precios en SQL.
    4. Si Superfudis devuelve error o `429 Too Many Requests`, aplica *fallback* devolviendo el último precio guardado (o un aviso) sin romper la aplicación.
- **`PUT /api/prices/{ingredientCacheId}/manual`** — Permite sobrescribir manualmente el precio de un ingrediente (`IsManualOverride = true`).

---

## Notas de diseño
- **Seguridad:** El frontend nunca llama directamente a la API del LLM ni a Superfudis; todas las claves se gestionan en el backend.
- **Documentación viva:** ASP.NET Core expondrá estas rutas mediante Swagger/OpenAPI para pruebas rápidas durante el desarrollo.