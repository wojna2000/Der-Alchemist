=== Lud_Krasny_Start ===
Witam, co cię tu sprowadza?
[Lud Krasny] Liczę na szybką obsługę.
~UnlockNote(0)

-> Lud_Krasny_Menu1

=== Lud_Krasny_Menu1 ===
* W czym mogę pomóc?
[Lud Krasny] Boli mnie brzuch i mam gorączkę.
~UnlockNote(1)

-> Lud_Krasny_Menu2

* Dzieje się coś ciekawego u was?
[Lud Krasny] Słyszałem, że ceny żelaza znowu pójdą w górę.
~UnlockNote(3)

-> Lud_Krasny_Menu1

*Wiem już wszystko. Zabieram się do roboty!
~Pause()

-> END

=== Lud_Krasny_Menu2 ===
* Czy masz na coś alergie?
[Lud Krasny] Nie lubię ryb. Wszystko mnie po nich swędzi.
~UnlockNote(2)

-> Lud_Krasny_Menu2

* [Powrót]
~Pause()

-> Lud_Krasny_Menu1