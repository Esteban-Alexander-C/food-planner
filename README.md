# SmartMeal Planner

Planificador semanal de comidas familiares impulsado por IA y comparativa de precios de supermercados.

## El problema
Organizar las comidas en una casa donde conviven personas con objetivos nutricionales distintos (por ejemplo, ganancia muscular y pérdida de peso) genera mucha carga mental. Cocinar menús completamente separados no es práctico ni económico.

## La solución
Una aplicación web que genera un **menú semanal basado en una base común**, ajustando raciones y acompañamientos según el perfil de cada miembro. Además, unifica la lista de la compra, aprende del *feedback* de la casa y estima el coste semanal integrándose con **Superfudis API** de forma eficiente.

## Stack Tecnológico
- **Frontend:** React + TypeScript
- **Backend:** ASP.NET Core (C#) — API REST
- **Base de datos:** SQL (Entity Framework Core)
- **IA:** API de LLM (salidas estructuradas en JSON)
- **Integración externa:** Superfudis API (comparativa de precios en España)

## Decisiones de arquitectura (Trade-offs)
- **Caché de precios en SQL (`IngredientsCache`):** Superfudis aplica un límite estricto de 3 peticiones/minuto por IP y hasta 10 productos por petición. En lugar de consultar precios en tiempo real al cargar la pantalla, la API guarda los precios localmente con fecha de caducidad y permite refrescarlos por lotes bajo demanda.
- **Resiliencia ante fallos:** Si la API externa de precios no responde o se alcanza el límite de uso, la aplicación sigue funcionando utilizando el último precio almacenado o uno editable manualmente.
- **IA para tareas combinatorias, SQL para el resto:** El LLM se utiliza únicamente para generar menús balanceados y listas de ingredientes en formato JSON; el almacenamiento, el historial y los cálculos se resuelven con lógica tradicional.

## Estado del proyecto
En fase de diseño y desarrollo del MVP. Plan técnico en [docs/PLAN.md](./docs/PLAN.md).