import { useCallback, useEffect, useState } from 'react';
import type { HouseholdMember, MealPlan, ShoppingListItem } from './types';
import { getLatestMealPlan, getMembers, getShoppingList } from './services/api';
import { MembersTab } from './components/MembersTab';
import { MealPlanTab } from './components/MealPlanTab';
import { ShoppingListTab } from './components/ShoppingListTab';

type Tab = 'plan' | 'shopping' | 'members';

function App() {
  const [activeTab, setActiveTab] = useState<Tab>('plan');
  const [members, setMembers] = useState<HouseholdMember[]>([]);
  const [mealPlan, setMealPlan] = useState<MealPlan | null>(null);
  const [shoppingItems, setShoppingItems] = useState<ShoppingListItem[]>([]);
  const [loading, setLoading] = useState(true);

  const loadMembers = useCallback(async () => {
    const data = await getMembers();
    setMembers(data);
  }, []);

  const loadShopping = useCallback(async (planId: number) => {
    const items = await getShoppingList(planId);
    setShoppingItems(items);
  }, []);

  useEffect(() => {
    async function init() {
      try {
        const [membersData, latestPlan] = await Promise.all([
          getMembers(),
          getLatestMealPlan(),
        ]);
        setMembers(membersData);
        setMealPlan(latestPlan);
        if (latestPlan) {
          await loadShopping(latestPlan.id);
        }
      } finally {
        setLoading(false);
      }
    }
    init();
  }, [loadShopping]);

  async function handlePlanGenerated(newPlan: MealPlan) {
    setMealPlan(newPlan);
    await loadShopping(newPlan.id);
  }

  return (
    <div className="container py-4">
      <header className="mb-4">
        <h1 className="h3 mb-1">SmartMeal Planner</h1>
        <p className="text-muted mb-0">
          Menús semanales con IA, raciones adaptadas y comparador de precios
        </p>
      </header>

      <ul className="nav nav-tabs mb-4">
        <li className="nav-item">
          <button
            className={`nav-link ${activeTab === 'plan' ? 'active' : ''}`}
            onClick={() => setActiveTab('plan')}
          >
            Menú Semanal
          </button>
        </li>
        <li className="nav-item">
          <button
            className={`nav-link ${activeTab === 'shopping' ? 'active' : ''}`}
            onClick={() => setActiveTab('shopping')}
          >
            Lista de la Compra ({shoppingItems.length})
          </button>
        </li>
        <li className="nav-item">
          <button
            className={`nav-link ${activeTab === 'members' ? 'active' : ''}`}
            onClick={() => setActiveTab('members')}
          >
            Miembros ({members.length})
          </button>
        </li>
      </ul>

      {loading ? (
        <div className="text-center py-5">
          <div className="spinner-border text-primary" role="status" />
          <p className="text-muted mt-2">Cargando datos...</p>
        </div>
      ) : (
        <>
          {activeTab === 'plan' && (
            <MealPlanTab mealPlan={mealPlan} onPlanGenerated={handlePlanGenerated} />
          )}
          {activeTab === 'shopping' && (
            <ShoppingListTab
              items={shoppingItems}
              onRefresh={() => (mealPlan ? loadShopping(mealPlan.id) : Promise.resolve())}
            />
          )}
          {activeTab === 'members' && (
            <MembersTab members={members} onRefresh={loadMembers} />
          )}
        </>
      )}
    </div>
  );
}

export default App;
