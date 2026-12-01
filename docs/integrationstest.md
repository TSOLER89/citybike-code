# Integrationstest: administratörsfunktionen kräver nyckel

## Syfte

Syftet med testet är att kontrollera att en användare utan API-nyckel inte får tillgång till kundlistan.Testet motsvarar testfall T11 från lektion 1.

## Förutsättningar

API:et startas i en testserver med hjälp av WebApplicationFactory. Vi använder testdata i stället
för en riktig databas.

## Anrop

GET /api/admin/customers

Anropet skickas utan X-Api-Key i HTTP-headern.

## Förväntat resultat

API:et ska returnera statuskod 401 Unauthorized. Användaren ska inte få tillgång till kundlistan.

## Hur det körs

Testerna körs med kommandot:
dotnet test tests/CityBike.Api.Tests
Resultatet ska visa fem godkända tester och inga misslyckade tester.
