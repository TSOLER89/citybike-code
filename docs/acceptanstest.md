# Acceptanstest för CityBike

## US1 Registrera konto

Scenario: Registrera ett konto med giltiga uppgifter
Given kunden är 18 år och har e-postadressen kund@example.com
When kunden registrerar ett konto
Then skapas kontot
Spårbarhet: US1
Nivå om det automatiseras: systemtest

Scenario: Registrera ett konto när kunden är under 18 år
Given kunden är 17 år och har e-postadressen kund@example.com
When kunden registrerar ett konto
Then nekas registreringen
And inget konto skapas
Spårbarhet: US1
Nivå om det automatiseras: integrationstest

Scenario: Registrera ett konto med ogiltig e-postadress
Given kunden är 25 år och har e-postadressen kundexample.com
When kunden registrerar ett konto
Then nekas registreringen
And inget konto skapas
Spårbarhet: US1
Nivå om det automatiseras: integrationstest

## US2 Boka och låsa upp

Scenario: Boka och låsa upp en ledig cykel
Given kunden har ett giltigt konto och inga aktiva bokningar
And cykel 12 har status Available och 80 procent batteri
When kunden bokar cykel 12
Then bokningen godkänns
And cykeln låses upp
Spårbarhet: US2
Nivå om det automatiseras: systemtest

Scenario: Boka en cykel som redan är bokad
Given cykel 12 har status Booked
When kunden försöker boka cykel 12
Then visas meddelandet "Cykeln är inte ledig"
And ingen upplåsning skickas
Spårbarhet: US2, B3
Nivå om det automatiseras: enhetstest

Scenario: Boka en cykel med för låg batterinivå
Given kunden har ett giltigt konto och inga aktiva bokningar
And cykel 15 har status Available och 5 procent batteri
When kunden försöker boka cykel 15
Then nekas bokningen
And ingen upplåsning skickas
Spårbarhet: US2
Nivå om det automatiseras: enhetstest

## US3 Se priset

Scenario: Se priset efter en resa på 61 sekunder
Given kunden har cyklat i 61 sekunder
When kunden lämnar tillbaka cykeln
Then visas priset 15 kr
Spårbarhet: US3, P1, P2
Nivå om det automatiseras: enhetstest

Scenario: Se priset efter en lång resa
Given kunden har cyklat i 100 minuter
When kunden lämnar tillbaka cykeln
Then visas priset 250 kr
Spårbarhet: US3, P3
Nivå om det automatiseras: enhetstest

Scenario: Beräkna priset med en ogiltig restid
Given kundens registrerade restid är -1 sekund
When kunden lämnar tillbaka cykeln
Then nekas prisberäkningen
And inget belopp debiteras
Spårbarhet: US3
Nivå om det automatiseras: integrationstest

## US4 Få kvitto

Scenario: Student får kvitto med rabatt
Given kunden är student och har cyklat i 36 minuter
And priset före rabatt är 100 kr
And kunden har e-postadressen student@example.com
When kvittot skickas
Then får kunden ett kvitto via e-post
And kvittot visar 36 minuter, pris 100 kr, rabatt 10 procent och belopp att betala 90 kr
Spårbarhet: US4
Nivå om det automatiseras: integrationstest

Scenario: Pensionär får kvitto med rabatt
Given kunden är pensionär och har cyklat i 36 minuter
And priset före rabatt är 100 kr
And kunden har e-postadressen kund@example.com
When kvittot skickas
Then visar kvittot 36 minuter, pris 100 kr, rabatt 20 procent och belopp att betala 80 kr
Spårbarhet: US4
Nivå om det automatiseras: integrationstest

Scenario: Personal får kvitto med rabatt
Given kunden är personal och har cyklat i 36 minuter
And priset före rabatt är 100 kr
And kunden har e-postadressen personal@example.com
When kvittot skickas
Then visar kvittot 36 minuter, pris 100 kr, rabatt 50 procent och belopp att betala 50 kr
Spårbarhet: US4
Nivå om det automatiseras: integrationstest

Scenario: Kunden har en ogiltig e-postadress
Given kunden har avslutat en resa som kostar 100 kr
And kunden har e-postadressen kundexample.com
When systemet försöker skicka kvittot
Then skickas inget kvitto
Spårbarhet: US4
Nivå om det automatiseras: enhetstest

## US5 Underhåll av cykel

Scenario: Kunden försöker boka en cykel som är under underhåll
Given cykel 20 har status Maintenance
And kunden har ett giltigt konto och inga aktiva bokningar
When kunden försöker boka cykel 20
Then nekas bokningen
And ingen upplåsning skickas
Spårbarhet: US5
Nivå om det automatiseras: enhetstest

Scenario: Kunden bokar en cykel efter avslutat underhåll
Given teknikern har ändrat status på cykel 20 från Maintenance till Available
And cykeln har 80 procent batteri
And kunden har ett giltigt konto och inga aktiva bokningar
When kunden bokar cykel 20
Then godkänns bokningen
And cykeln låses upp
Spårbarhet: US5
Nivå om det automatiseras: systemtest

## US6 Skydd av kunduppgifter

Scenario: Behörig administratör hämtar kunduppgifter
Given administratören har en giltig API-nyckel
When administratören anropar GET /api/admin/customers
Then returneras statuskod 200 OK
And kunduppgifterna visas
Spårbarhet: US6
Nivå om det automatiseras: integrationstest

Scenario: Obehörig användare försöker hämta kunduppgifter
Given användaren saknar API-nyckel
When användaren anropar GET /api/admin/customers
Then returneras statuskod 401 Unauthorized
And inga kunduppgifter visas
Spårbarhet: US6
Nivå om det automatiseras: integrationstest

Scenario: Användaren har en ogiltig API-nyckel
Given användaren har API-nyckeln invalid-key
When användaren anropar GET /api/admin/customers
Then returneras statuskod 401 Unauthorized
And inga kunduppgifter visas
Spårbarhet: US6
Nivå om det automatiseras: integrationstest

## Reflektion

Jag tycker att scenarierna där kunden bokar och låser upp en cykel samt får ett kvitto via e-post även behöver testas manuellt. Det är viktigt att kontrollera att cykeln verkligen låses upp och att kunden får ett tydligt och korrekt kvitto. Prisberäkning, rabattregler och behörighetskontroller passar däremot bra att automatisera eftersom de har tydliga förväntade resultat.
