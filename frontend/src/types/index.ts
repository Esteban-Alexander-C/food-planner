export interface HouseholdMember {
  id: number;
  name: string;
  goal: 'Surplus' | 'Deficit' | 'Maintenance' | string;
  dietaryNotes: string;
}

export interface Meal {
  id: number;
  mealPlanId: number;
  dayOfWeek: string;
  mealType: string;
  dishName: string;
  baseDescription: string;
  portionNotes: string;
}

export interface CachedPrice {
  id: number;
  bestSupermarket: string;
  price: number;
  unit: string;
  isManualOverride: boolean;
  lastUpdatedAt: string;
}

export interface ShoppingListItem {
  id: number;
  mealPlanId: number;
  name: string;
  quantityText: string;
  isChecked: boolean;
  cachedPrice?: CachedPrice | null;
}

export interface MealPlan {
  id: number;
  weekStartDate: string;
  createdAt: string;
  meals: Meal[];
  shoppingListItems: ShoppingListItem[];
}

export interface MealFeedback {
  id: number;
  dishName: string;
  rating: 'Like' | 'Dislike' | 'TooHard' | string;
  comment: string;
  createdAt: string;
}
