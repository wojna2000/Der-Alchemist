VAR Herold_KCK_tatooClientCured_VAR = 0
VAR Herold_KCK_askingSameQuestionCount = 0
VAR Herold_KCK_firstTalk = false


=== Herold_KCK ===
{Herold_KCK_firstTalk:
-> Herold_KCK_03

}
<b><color=\#006400>[Ozajasz]</b> Dobry dzień, czego tu szukasz?
<b><color=purple>[Herold Klanu Czarnych Kłów]</b> Witaj orku, słyszałem, że leczych w swoim wozie okolicznych chorych.
<color=purple>Bardzo to szlachetne z twojej strony, ale na pewno rozumiesz, że istnieją na tym świecie kanalie, które marnują tylko tlen.
*[Zgódź się]
<color=\#006400>Rozumiem, jest wiele niedobrych stworzeń na ziemii.
<color=purple>Cieszy mnie twoja niewiarygodna byskotliwość. Musisz w takim razie wiedzieć, że nie powinieneś udzielać pomocy członkom Przeklętego Imperium, są to mordercy i gwałciciele, niezasługujący na niczyją pomoc.
-> Herold_KCK_01

*[Zaprotestuj]
<color=\#006400>Każda żywa istota, zasługuje na odrobinę, tej no...
<color=\#006400>Empetii!
<color=purple>Mylisz się mój drogi. W każdym razie, musisz wiedzieć, że nie powinieneś udzielać pomocy członkom Przeklętego Imperium, są to mordercy i gwałciciele, niezasługujący na niczyją pomoc.
-> Herold_KCK_01

=== Herold_KCK_01 ===
<color=purple>Posłuchaj lepiej mojej rady, zrozumiałeś mój zielony kolego?
~ Herold_KCK_firstTalk = true
*[Zrozumiałem]
<color=\#006400>Rozumiem, co mam nie rozumieć, nie leczyć złych ludziów, tylko tych dobrych.
<color=purple>Bardzo dobrze, widzę, że jesteś bardziej pojętny, niż wyglądasz!
-> Herold_KCK_02

+[Możesz mi to wyjaśnić?]
~ Herold_KCK_askingSameQuestionCount++
{Herold_KCK_askingSameQuestionCount > 2:
<color=purple>Nie będę się powtarzał w nieskończoność. Zrobisz to co mówię zielona pokrako, albo twoja głowa będzie zwisać z murów naszego zamku!
~Pause()

-> Herold_KCK_02

}
<color=purple>Dobrze, to jeszcze raz powolutku, nie leczyć złych ludzi z Przeklętego Imperium, oni bardzo źli, robią innym auł auł...
~Pause()

-> Herold_KCK_01

*[Nie zgadzam się]
<color=\#006400>Nie dobre to co proponujesz. Trzeba pomagać innym.
<color=purple>Posłuchaj mnie orku, jeśli nie posłuchasz mojej rady, twój błąd wytłumaczy ci nasz kat.
-> Herold_KCK_02
=== Herold_KCK_02 ===
<color=purple>Dobrze, to teraz uważ mi proszę miksturę, mojemu Panu w brzuchu się przelewa i okropnie boli go głowa.
<color=purple>I jeszcze jedno, zapamiętaj, że członkowie przeklętego imperium, noszą na ramieniu wypalony kształt miecza.
<color=purple>To znamie jest najprostszym sposobem na ich rozpoznanie.
~UnlockNote(0)

-> Herold_KCK_02_menu

=== Herold_KCK_02_menu ===
*[Coś jeszcze?]
<color=\#006400>Powinienem wiedzieć o czymś jeszcze?
<color=purple>Kasztelan jest człowiekiem zdrowym jak tur, trzeba mu pomóc tylko z tą chorobą.
~UnlockNote(1)

-> Herold_KCK_02_menu

*[Czemu tak nienawidzisz Przeklętego Imperium]
<color=\#006400>Co te Przeklęte Imperium ci zrobiło, że się go tak nie lubisz?
<color=purple>Najeżdżają nasze osady, chcą nas wpędzić w wojnę z Imperium Wschodzącego Słońca...
<color=purple>Czemu ja ci to właściwie tłumaczę? I tak nic nie zrozumiesz...
<color=purple>Rób miksturę i nie zadawaj zbędnych pytań!
~Pause()

-> Herold_KCK_02_menu

*[Zabieram się do pracy]
~ StartQuest(0)

<color=\#006400>Już szykuje pijadło, dla twojego Pana!
~Pause()

-> END

=== Herold_KCK_03 ===
<b><color=purple>[Herold Klanu Czarnych Kłów]</b>Witaj ponownie Orku.
{Herold_KCK_tatooClientCured_VAR == 0:
<color=purple>Widzę, że mnie posłuchałeś i nie leczyłeś tych obrzydliwych barbarzyńców, bardzo dobrze zrobiłeś.
<color=purple>Poproszę tę miksturę co ostatnio, Kasztelan dalej źle się czuje.


-> Herold_KCK_03_menu

}
{Herold_KCK_tatooClientCured_VAR == 1:
<color=purple>Widzę, że uleczyłeś tylko jednego niegodziwca, cóż można było przewidzieć, że istota twojego pokroju, nie da rady podołać w pełni temu zadaniu.
<color=purple>Cóż lepsze to niż nic, poproszę jeszcze o tę miksturę co ostatnio, mój Pan wciąż nie domaga.
~Pause()

-> Herold_KCK_03_menu

}
{Herold_KCK_tatooClientCured_VAR > 1:
<color=purple>Myślisz, że ujdzie ci to na sucho ostrzegałem cię, teraz poniesiesz konsekwencje swoich bezmyślnych czynów.
<color=purple>Ale za nim to, dawaj mi miksture zielony obszczańcu, mój Pan dalej jest w ciężkim stanie.
~Pause()

-> Herold_KCK_03_menu

}

=== Herold_KCK_03_menu ===
*[Przypomnij mi co mu dolega?]
<color=\#006400>Co dolega temu Panu?
<color=purple>Ból głowy i mdłości. A teraz zabieraj się za robotę!
~UnlockNote(0)
~UnlockNote(1)

-> Herold_KCK_03_menu

*[Już się robi]
~FinishQuest(0)

<color=\#006400>Pijadło zaraz będzie gotowe.
~Pause()

-> END


