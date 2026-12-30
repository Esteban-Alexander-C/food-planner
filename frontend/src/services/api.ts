import type {
  HouseholdMember,
  MealPlan,
  ShoppingListItem,
  MealFeedback,
} from '../types';

const API_BASE_URL = 'http://localhost:5271/api';

// --- Miembros ---
export async function getMembers(): Promise<HouseholdMember[]> {
  const res = await fetch(`${API_BASE_URL}/members`);
  if (!res.ok) throw new Error('Error al cargar miembros');
  return res.json();
}

export async function createMember(
  data: Omit<HouseholdMember, 'id'>
): Promise<HouseholdMember> {
  const res = await fetch(`${API_BASE_URL}/members`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(data),
  });
  if (!res.ok) throw new Error('Error al crear miembro');
  return res.json();
}

export async function deleteMember(id: number): Promise<void> {
  const res = await fetch(`${API_BASE_URL}/members/${id}`, {
    method: 'DELETE',
  });
  if (!res.ok) throw new Error('Error al eliminar miembro');
}

// --- Menú Semanal ---
export async function getLatestMealPlan(): Promise<MealPlan | null> {
  const res = await fetch(`${API_BASE_URL}/meal-plans/latest`);
  if (res.status === 404) return null;
  if (!res.ok) throw new Error('Error al cargar el menú semanal');
  return res.json();
}

export async function generateMealPlan(mealsPerDay = 2): Promise<MealPlan> {
  const res = await fetch(`${API_BASE_URL}/meal-plans/generate`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      weekStartDate: new Date().toISOString().split('T')[0],
      mealsPerDay,
    }),
  });
  if (!res.ok) throw new Error('Error al generar el menú con IA');
  return res.json();
}

// --- Lista de la compra ---
export async function getShoppingList(
  mealPlanId: number
): Promise<ShoppingListItem[]> {
  const res = await fetch(`${API_BASE_URL}/shopping-list/${mealPlanId}`);
  if (!res.ok) throw new Error('Error al cargar la lista de la compra');
  return res.json();
}

export async function toggleShoppingItem(id: number): Promise<ShoppingListItem> {
  const res = await fetch(`${API_BASE_URL}/shopping-list/items/${id}/toggle`, {
    method: 'PATCH',
  });
  if (!res.ok) throw new Error('Error al actualizar el producto');
  return res.json();
}

// --- Precios (Superfudis + Caché) ---
export async function comparePricesBatch(ingredientNames: string[]) {
  const res = await fetch(`${API_BASE_URL}/prices/compare-batch`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ ingredientNames }),
  });
  if (!res.ok) throw new Error('Error al comparar precios');
  return res.json();
}

export async function getFeedback(): Promise<MealFeedback[]> {
  const res = await fetch(`${API_BASE_URL}/feedback`);
  if (!res.ok) throw new Error('Error al cargar valoraciones');
  return res.json();
}

// --- Feedback ---
export async function sendFeedback(data: {
  dishName: string;
  rating: 'Like' | 'Dislike' | 'TooHard';
  comment?: string;
}): Promise<MealFeedback> {
  const res = await fetch(`${API_BASE_URL}/feedback`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ ...data, comment: data.comment ?? '' }),
  });
  if (!res.ok) throw new Error('Error al guardar valoración');
  return res.json();
}
