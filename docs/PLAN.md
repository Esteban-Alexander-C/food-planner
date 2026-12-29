# Plan de Desarrollo — SmartMeal Planner

Documento de referencia para mantener el foco en el MVP y evitar la sobreingeniería.

## 1. Alcance del MVP (V1)
**Sí entra:**
- [ ] CRUD de miembros de la casa (`HouseholdMembers`) con objetivo nutricional y preferencias.
- [ ] Generación de menú semanal con IA (plato base + ajuste de raciones por perfil).
- [ ] Sistema de *feedback* rápido (Me gusta / No me gusta / Muy laborioso) para influir en futuros menús.
- [ ] Lista de la compra semanal unificada.
- [ ] Integración con Superfudis API por lotes (máximo 10 productos) con caché en base de datos SQL.

**NO entra en el MVP (Posible V2):**
- Autenticación multi-usuario / múltiples familias en la nube.
- Lectura de fotos de la nevera o tickets.
- Sincronización en tiempo real con apps de supermercados.

## 2. Modelo de Datos (Base de Datos)
1. **`HouseholdMembers`**: `Id`, `Name`, `Goal` (Surplus / Deficit / Maintenance), `DietaryNotes`.
2. **`MealPlans`**: `Id`, `WeekStartDate`, `CreatedAt`, `EstimatedTotalCost`.
3. **`Meals`**: `Id`, `MealPlanId`, `DayOfWeek`, `MealType`, `DishName`, `BaseDescription`, `PortionAdjustmentsJson`.
4. **`MealFeedback`**: `Id`, `DishName`, `Rating` (Like / Dislike / TooHard), `Comment`, `CreatedAt`.
5. **`IngredientsCache`**: `Id`, `NormalizedName`, `BestSupermarket`, `Price`, `Unit`, `LastUpdatedAt`, `IsManualOverride`.
6. **`ShoppingListItems`**: `Id`, `MealPlanId`, `IngredientName`, `Quantity`, `Unit`, `IsChecked`, `IngredientsCacheId` (nullable).

## 3. Fases de construcción
1. **Diseño de contratos:** Definir endpoints de la API REST y formato JSON del prompt de IA.
2. **Backend (ASP.NET Core):** Crear proyecto, configurar Entity Framework Core, migraciones y CRUD básico.
3. **Integración IA y Superfudis:** Servicios desacoplados con manejo de errores, caché y límite de peticiones.
4. **Frontend (React + TypeScript):** Vistas de perfiles, calendario semanal, feedback y lista de la compra.
5. **Documentación y despliegue:** Actualizar el README con instrucciones de arranque y publicar demo.
