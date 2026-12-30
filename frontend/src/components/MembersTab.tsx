import { useState } from 'react';
import type { HouseholdMember } from '../types';
import { createMember, deleteMember } from '../services/api';

interface Props {
  members: HouseholdMember[];
  onRefresh: () => Promise<void>;
}

const GOAL_BADGE: Record<string, { label: string; className: string }> = {
  Surplus: { label: 'Superávit', className: 'bg-success' },
  Deficit: { label: 'Déficit', className: 'bg-warning text-dark' },
  Maintenance: { label: 'Mantenimiento', className: 'bg-info text-dark' },
};

export function MembersTab({ members, onRefresh }: Props) {
  const [name, setName] = useState('');
  const [goal, setGoal] = useState<'Surplus' | 'Deficit' | 'Maintenance'>('Maintenance');
  const [dietaryNotes, setDietaryNotes] = useState('');
  const [saving, setSaving] = useState(false);

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    if (!name.trim()) return;

    setSaving(true);
    try {
      await createMember({ name: name.trim(), goal, dietaryNotes: dietaryNotes.trim() });
      setName('');
      setDietaryNotes('');
      await onRefresh();
    } finally {
      setSaving(false);
    }
  }

  async function handleDelete(id: number) {
    await deleteMember(id);
    await onRefresh();
  }

  return (
    <div className="row g-4">
      <div className="col-md-5">
        <div className="card shadow-sm">
          <div className="card-body">
            <h5 className="card-title mb-3">Añadir miembro</h5>
            <form onSubmit={handleSubmit}>
              <div className="mb-3">
                <label className="form-label">Nombre</label>
                <input
                  type="text"
                  className="form-control"
                  value={name}
                  onChange={(e) => setName(e.target.value)}
                  placeholder="Ej: Ana"
                  required
                />
              </div>

              <div className="mb-3">
                <label className="form-label">Objetivo nutricional</label>
                <select
                  className="form-select"
                  value={goal}
                  onChange={(e) => setGoal(e.target.value as 'Surplus' | 'Deficit' | 'Maintenance')}
                >
                  <option value="Surplus">Superávit calórico (ganar masa)</option>
                  <option value="Deficit">Déficit calórico (definir/bajar)</option>
                  <option value="Maintenance">Mantenimiento</option>
                </select>
              </div>

              <div className="mb-3">
                <label className="form-label">Notas o preferencias</label>
                <textarea
                  className="form-control"
                  rows={2}
                  value={dietaryNotes}
                  onChange={(e) => setDietaryNotes(e.target.value)}
                  placeholder="Ej: Sin lactosa, prefiere cenas ligeras..."
                />
              </div>

              <button type="submit" className="btn btn-primary w-100" disabled={saving}>
                {saving ? 'Guardando...' : 'Guardar miembro'}
              </button>
            </form>
          </div>
        </div>
      </div>

      <div className="col-md-7">
        <div className="card shadow-sm">
          <div className="card-body">
            <h5 className="card-title mb-3">Miembros de la casa ({members.length})</h5>
            {members.length === 0 ? (
              <p className="text-muted mb-0">Aún no hay miembros. Añade el primero a la izquierda.</p>
            ) : (
              <ul className="list-group list-group-flush">
                {members.map((m) => {
                  const badge = GOAL_BADGE[m.goal] ?? { label: m.goal, className: 'bg-secondary' };
                  return (
                    <li key={m.id} className="list-group-item d-flex justify-content-between align-items-start px-0">
                      <div>
                        <div className="fw-semibold">
                          {m.name}{' '}
                          <span className={`badge ${badge.className} ms-1`}>{badge.label}</span>
                        </div>
                        {m.dietaryNotes && (
                          <small className="text-muted">{m.dietaryNotes}</small>
                        )}
                      </div>
                      <button
                        className="btn btn-sm btn-outline-danger"
                        onClick={() => handleDelete(m.id)}
                      >
                        Eliminar
                      </button>
                    </li>
                  );
                })}
              </ul>
            )}
          </div>
        </div>
      </div>
    </div>
  );
}
