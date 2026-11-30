# Gränsfall i PriceCalculator

## Värden jag testar

- -1 sekund: Ska kasta ArgumentOutOfRangeException eftersom tiden inte får vara negativ.
- 0 sekunder: Ska kosta 10 kr eftersom upplåsningsavgiften alltid gäller.
- 1 sekund: Ska kosta 12,50 kr eftersom den första minuten har påbörjats.
- 59 sekunder: Ska kosta 12,50 kr eftersom det är precis före en hel minut.
- 60 sekunder: Ska kosta 12,50 kr eftersom det är exakt en minut.
- 61 sekunder: Ska kosta 15 kr eftersom den andra minuten har påbörjats.
- 120 sekunder: Ska kosta 15 kr eftersom det är exakt två minuter.
- 121 sekunder: Ska kosta 17,50 kr eftersom den tredje minuten har påbörjats.
- 5760 sekunder: Ska kosta 250 kr eftersom resan når maxpriset.
- 5761 sekunder: Ska fortfarande kosta 250 kr eftersom priset inte får överstiga maxpriset.

## Varför de är intressanta

- Negativa tider kontrollerar hur systemet hanterar ogiltig indata.
- Värden runt 0 sekunder kontrollerar upplåsningsavgiften.
- Värden runt 60 och 120 sekunder kontrollerar att påbörjade minuter räknas rätt.
- Värden runt 5760 sekunder kontrollerar att maxpriset inte överskrids.
