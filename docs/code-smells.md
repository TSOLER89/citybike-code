# Code smells i ReceiptHelper

## Före

1. **Code smell:** Poor naming (otydliga namn)  
   Var: Rad 7, 9, 26, 31, 38 och 55.  
   Åtgärd: Byta namn på parametrar och variabler så att det blir lättare att förstå vad de används till.

2. **Code smell:** Long method (lång metod)  
   Var: Rad 7–69.  
   Åtgärd: Dela upp metoden Make i mindre metoder som ansvarar för olika uppgifter.

3. **Code smell:** Magic numbers (magiska tal)  
   Var: Rad 26–49.  
   Åtgärd: Använda konstanter med tydliga namn för exempelvis sekunder per minut och rabattsatser.

4. **Code smell:** Duplicated code (upprepad kod)  
   Var: Rad 37, 53 och 56.  
   Åtgärd: Skapa en gemensam metod för att formatera belopp så att samma kod inte behöver upprepas.

5. **Code smell:** Deep nesting (nästlade if-satser)  
   Var: Rad 10–24 och 57–67.  
   Åtgärd: Förenkla if-satserna så att koden blir lättare att läsa och följa.

6. **Code smell:** Primitive obsession  
   Var: Rad 7 och 39–49.  
   Åtgärd: Använda en enum för kundtyper i stället för heltal så att det blir tydligare vilken kundtyp det handlar om.

7. **Code smell:** Duplicated logic (duplicerad logik)  
   Var: Rad 26–35.  
   Åtgärd: Återanvända PriceCalculator i stället för att ha en separat prisberäkning i ReceiptHelper.

8. **Code smell:** Long parameter list (lång parameterlista)  
   Var: Rad 7.  
   Åtgärd: Undersöka möjligheten att samla parametrarna i en klass eller record.

## Efter

Vad blev bättre:

Vad återstår:

En sak jag medvetet lät vara, och varför:
