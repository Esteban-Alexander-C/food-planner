import { useState } from 'react';
import type { ShoppingListItem } from '../types';
import { comparePricesBatch, toggleShoppingItem } from '../services/api';

interface Props {
  items: ShoppingListItem[];
  onRefresh: () => Promise<void>;
}

export function ShoppingListTab({ items, onRefresh }: Props) {
  const [comparing, setComparing] = useState(false);
  const [message, setMessage] = useState<string | null>(null);

  const missingPriceNames = items
    .filter((item) => !item.cachedPrice)
    .map((item) => item.name);

  async function handleToggle(id: number) {
    await toggleShoppingItem(id);
    await onRefresh();
  }

  async function handleCompareBatch() {
    const batch = missingPriceNames.slice(0, 10);
    if (batch.length === 0) return;

    setComparing(true);
    setMessage(null);
    try {
      await comparePricesBatch(batch);
      await onRefresh();
      setMessage(`Comparados ${batch.length} productos con Superfudis y guardados en caché.`);
    } catch {
      setMessage('No se pudieron actualizar los precios en este momento.');
    } finally {
      setComparing(false);
    }
  }

  const totalEstimated = items.reduce(
    (sum, item) => sum + (item.cachedPrice?.price ?? 0),
    0
  );

  return (
    <div className="card shadow-sm">
      <div className="card-body">
        <div className="d-flex flex-wrap justify-content-between align-items-center mb-3 gap-2">
          <div>
            <h4 className="mb-0">Lista de la Compra ({items.length})</h4>
            <small className="text-muted">
              Total estimado (productos con precio): <strong>{totalEstimated.toFixed(2)} €</strong>
            </small>
          </div>

          <button
            className="btn btn-primary"
            onClick={handleCompareBatch}
            disabled={comparing || missingPriceNames.length === 0}
          >
            {comparing
              ? 'Consultando Superfudis...'
              : missingPriceNames.length > 0
                ? `Comparar precios (${Math.min(missingPriceNames.length, 10)} de ${missingPriceNames.length})`
                : 'Todos los precios actualizados'}
          </button>
        </div>

        {message && <div className="alert alert-info py-2">{message}</div>}

        {items.length === 0 ? (
          <p className="text-muted mb-0">
            Genera un menú semanal primero para ver la lista de la compra unificada.
          </p>
        ) : (
          <ul className="list-group list-group-flush">
            {items.map((item) => (
              <li
                key={item.id}
                className="list-group-item d-flex flex-wrap justify-content-between align-items-center px-0 gap-2"
              >
                <div className="form-check">
                  <input
                    className="form-check-input"
                    type="checkbox"
                    checked={item.isChecked}
                    onChange={() => handleToggle(item.id)}
                    id={`item-${item.id}`}
                  />
                  <label
                    className={`form-check-label ${item.isChecked ? 'text-decoration-line-through text-muted' : ''}`}
                    htmlFor={`item-${item.id}`}
                  >
                    <strong>{item.name}</strong>{' '}
                    <span className="text-muted">({item.quantityText})</span>
                  </label>
                </div>

                {item.cachedPrice ? (
                  <span className="badge bg-success-subtle text-success-emphasis border border-success-subtle">
                    {item.cachedPrice.price.toFixed(2)} € · {item.cachedPrice.bestSupermarket}
                  </span>
                ) : (
                  <span className="badge bg-light text-muted border">Sin precio aún</span>
                )}
              </li>
            ))}
          </ul>
        )}
      </div>
    </div>
  );
}
