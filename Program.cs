using NavigationPropertyDemo.ECommerce;
using NavigationPropertyDemo.HealthCare;
using NavigationPropertyDemo.Library;

// ============================================================================
//  Navigation Property Demo - runs the 3 projects one after the other.
//  Each demo: (1) creates its own SQL Server database, (2) seeds data through
//  navigation properties, (3) reads it back using Include / ThenInclude.
//  Run it with:   dotnet run
// ============================================================================

try
{
    ECommerceDemo.Run();   // Project 1 -> database: ECommerceDb
    LibraryDemo.Run();     // Project 2 -> database: LibraryDb
    HealthCareDemo.Run();  // Project 3 -> database: HealthCareDb

    Console.WriteLine("Done. Open SSMS, expand each database and create a Database Diagram for your screenshots.");
}
catch (Exception ex)
{
    // The most common reason is a wrong connection string (LocalDB not installed).
    Console.WriteLine("Something went wrong: " + ex.Message);
    Console.WriteLine("Check the ConnectionString inside each *DbContext.cs file.");
}
