=== Gimli_Start ===
<b><color=red>[Dramlin]<\b> Ojoj alchemiku...
<color=red>Potrzebuje na gwałt twoich medykamentów!
~UnlockNote(0)

-> Gimli_Menu1

=== Gimli_Menu1 ===
* Co się dzieje?
<color=red>Wysypało mnie na całym ciele, do tego głowa mi pęka, tak jakby maszerował po niej imperialny legion.
~UnlockNote(1)

-> Gimli_Menu2

* Co słychać tam na dole?
~EmotionChange(2)
<color=red>Chędożony begard się znalazł... wróć proszę do robienia mikstury, dostatecznie dużo już wycierpiałem.
~EmotionChange(0)

-> Gimli_Menu1

*Wiem już wszystko. Zabieram się do roboty!
~Pause()

-> END

=== Gimli_Menu2 ===
* Coś jeszcze o czym powinienem wiedzieć?
<color=red>Nic o czym mi wiadomo.
~Pause()

-> Gimli_Menu2

* [Powrót]
Na ten moment to chyba wszystko.
~Pause()

-> Gimli_Menu1