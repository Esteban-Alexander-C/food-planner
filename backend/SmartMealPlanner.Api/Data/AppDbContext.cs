using Microsoft.EntityFrameworkCore;
using SmartMealPlanner.Api.Models;

namespace SmartMealPlanner.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<HouseholdMember> HouseholdMembers => Set<HouseholdMember>();
    public DbSet<IngredientCache> IngredientsCache => Set<IngredientCache>();
    public DbSet<MealPlan> MealPlans => Set<MealPlan>();
    public DbSet<Meal> Meals => Set<Meal>();
    public DbSet<ShoppingListItem> ShoppingListItems => Set<ShoppingListItem>();
    public DbSet<MealFeedback> MealFeedbacks => Set<MealFeedback>();
}
