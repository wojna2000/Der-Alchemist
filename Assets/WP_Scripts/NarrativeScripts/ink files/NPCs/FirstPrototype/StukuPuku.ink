=== Stuku_Puku_Start ===
Witam w czym mogę pomóc?
[Stuku Puku] Nie mam czasu długo tu siedzieć.
~UnlockNote(0)

-> Stuku_Puku_Menu1

=== Stuku_Puku_Menu1 ===
* Co ci dolega?
[Stuku Puku] Wszystko mnie swędzi, mam krosty na całej skórze, a do tego gorączkę.
~UnlockNote(1)

-> Stuku_Puku_Menu2

* Dzieje się tu coś ostatnio wartego uwagi?
[Stuku Puku] W lasach jest coraz mniej zwierzyny. Mój klan zaraz będzie się musiał przerzucić na inne mięso…
~UnlockNote(3)

-> Stuku_Puku_Menu1

*Wiem już wszystko. Zabieram się do roboty!
~Pause()

-> END

=== Stuku_Puku_Menu2 ===
* Czy masz jakieś alergie?
[Stuku Puku] Na widok kota płacze.
~UnlockNote(2)

-> Stuku_Puku_Menu2

* [Powrót]
Na ten moment to chyba wszystko.
~Pause()

-> Stuku_Puku_Menu1