# Minutnik Pomodoro

Prosty minutnik w Avalonia: praca, przerwa, licznik skończonych cykli i historia cykli.

## Cztery liczby z lekcji

Data: 03.12.2026. Narzędzie: Antigravity. Model: Claude Opus 4.6.

| Co | Wartość |
|---|---|
| Pierwsza wiadomość do agenta po polsku | 170 tokenów |
| Ta sama wiadomość po angielsku | 134 tokeny |
| Okno kontekstu modelu | 1 000 000 tokenów (1M) |
| Maksymalna długość odpowiedzi | 128 000 tokenów (128K) |

Źródło dla okna kontekstu i maksymalnej odpowiedzi: https://platform.claude.com/docs/en/models/opus-4-6/overview

## Próba: długość pracy `25,5` i `25.5`

Do pola „Praca (min)" wpisałem po kolei obie wartości.

- `25,5`: pole pokazalo 25,5 jakby sie wpisalo, ale jednak po wciśnięciu start, czas zaokrąglił się do 26 minut.
- `25.5`: to samo co wyżej napisane, tylko że zaokrąglił się do 25 minut, nie do 26.
