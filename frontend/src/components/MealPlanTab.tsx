import { useEffect, useState } from 'react';
import type { Meal, MealPlan } from '../types';
import { generateMealPlan, getFeedback, sendFeedback } from '../services/api';


interface Props {
  mealPlan: MealPlan | null;
  onPlanGenerated: (plan: MealPlan) => void;
}

export function MealPlanTab({ mealPlan, onPlanGenerated }: Props) {
  const [generating, setGenerating] = useState(false);
  const [feedbackSent, setFeedbackSent] = useState<Record<string, string>>({});
  const [error, setError] = useState<string | null>(null);

    useEffect(() => {
    async function loadExistingFeedback() {
      try {
        const list = await getFeedback();
        const map: Record<string, string> = {};
        // Tu backend devuelve el feedback ordenado del más reciente al más antiguo.
        // Guardamos solo la valoración más reciente de cada plato.
        for (const item of list) {
          if (!map[item.dishName]) {
            map[item.dishName] = item.rating;
          }
        }
        setFeedbackSent(map);
      } catch {
        // Si falla la carga inicial, no bloqueamos el menú
      }
    }
    loadExistingFeedback();
  }, []);

  async function handleGenerate() {
    setGenerating(true);
    setError(null);
    try {
      const newPlan = await generateMealPlan(2);
      onPlanGenerated(newPlan);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al generar el menú.');
    } finally {
      setGenerating(false);
    }
  }

  async function handleRate(dishName: string, rating: 'Like' | 'Dislike' | 'TooHard') {
    await sendFeedback({ dishName, rating });
    setFeedbackSent((prev) => ({ ...prev, [dishName]: rating }));
  }

  // Agrupar comidas por día de la semana
  const mealsByDay = (mealPlan?.meals ?? []).reduce<Record<string, Meal[]>>((acc, meal) => {
    if (!acc[meal.dayOfWeek]) acc[meal.dayOfWeek] = [];
    acc[meal.dayOfWeek].push(meal);
    return acc;
  }, {});

  return (
    <div>
      <div className="d-flex flex-wrap justify-content-between align-items-center mb-4 gap-2">
        <div>
          <h4 className="mb-0">Menú Semanal</h4>
          {mealPlan && (
            <small className="text-muted">
              Semana del {new Date(mealPlan.weekStartDate).toLocaleDateString('es-ES')}
            </small>
          )}
        </div>

        <button
          className="btn btn-success"
          onClick={handleGenerate}
          disabled={generating}
        >
          {generating ? 'Generando con IA...' : 'Generar nuevo menú semanal'}
        </button>
      </div>

      {error && <div className="alert alert-danger">{error}</div>}

      {!mealPlan ? (
        <div className="card shadow-sm">
          <div className="card-body text-center py-5">
            <p className="text-muted mb-3">Todavía no has generado ningún menú semanal.</p>
            <button className="btn btn-success" onClick={handleGenerate} disabled={generating}>
              {generating ? 'Generando...' : 'Crear mi primer menú con IA'}
            </button>
          </div>
        </div>
      ) : (
        <div className="row g-3">
          {Object.entries(mealsByDay).map(([day, meals]) => (
            <div key={day} className="col-12 col-lg-6">
              <div className="card h-100 shadow-sm">
                <div className="card-header fw-bold bg-light">{day}</div>
                <div className="card-body">
                  {meals.map((meal) => {
                    const rated = feedbackSent[meal.dishName];
                    return (
                      <div key={meal.id} className="mb-3 pb-3 border-bottom">
                        <div className="d-flex justify-content-between align-items-start gap-2">
                          <div>
                            <span className="badge bg-secondary me-2">{meal.mealType}</span>
                            <strong>{meal.dishName}</strong>
                          </div>
                        </div>
                        <p className="small text-muted mb-1 mt-1">{meal.baseDescription}</p>
                        <p className="small mb-2">
                          <strong>Raciones:</strong> {meal.portionNotes}
                        </p>

                        <div className="btn-group btn-group-sm" role="group">
                          <button
                            className={`btn ${rated === 'Like' ? 'btn-success' : 'btn-outline-success'}`}
                            onClick={() => handleRate(meal.dishName, 'Like')}
                          >
                            Me gusta
                          </button>
                          <button
                            className={`btn ${rated === 'Dislike' ? 'btn-danger' : 'btn-outline-danger'}`}
                            onClick={() => handleRate(meal.dishName, 'Dislike')}
                          >
                            No me gusta
                          </button>
                          <button
                            className={`btn ${rated === 'TooHard' ? 'btn-warning' : 'btn-outline-warning'}`}
                            onClick={() => handleRate(meal.dishName, 'TooHard')}
                          >
                            Muy difícil
                          </button>
                        </div>
                      </div>
                    );
                  })}
                </div>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
