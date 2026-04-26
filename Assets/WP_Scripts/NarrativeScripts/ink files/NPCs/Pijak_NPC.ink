VAR Pijak_NPC_firstTime = true

=== Pijak_NPC ===
{ Pijak_NPC_firstTime:
        Cześć, panie kierowniku, mógłbyś mi pomóc?
        ~ Pijak_NPC_firstTime = false
        -> Pijak_NPC_menu1

    - else:
        Cześć, panie kierowniku, mógłbyś mi znowu pomóc?
        -> Pijak_NPC_menu1
}

=== Pijak_NPC_menu1 ===

* Co Panu dolega?
    Jaki Panie kierowniku, ja Waledyk jestem.
    Boli mnie brzuch i nie widzę na oczy dobrze.
    -> Pijak_NPC_menu1

* Piło się co?
    Jak zawsze, Panie Kierowniku?
    -> Pijak_NPC_menu1

* Wiem wszystko co chciałem.
    To dobrze, bierzmy się do roboty.
    -> END