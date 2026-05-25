VAR Test_Klient_Quest_var = 0
VAR Test_Klient_Quest_firstTalk = false

=== Test_Klient_Quest_Stage01 ===

{Test_Klient_Quest_firstTalk:
-> Test_Klient_Quest_Stage02

-else:
-> Test_Klient_Quest
}
=== Test_Klient_Quest ===
Cześć, jestem klientem testowym, celem mojego życia jest udowodnić, że system działa.
Odpowiedz mi proszę na pytanie wolisz kobiety czy mężczyzn?
*Kobiety
Dziękuję za twoją odpowiedź.
~ Test_Klient_Quest_var = 0
~ Test_Klient_Quest_firstTalk = true
~ StartEvent("test_Event")
Nic mi nie dolega, podaj mi prosze pustą miksturę.

-> END
*Mężczyzn
Dziękuję za twoją odpowiedź.
~ Test_Klient_Quest_var = 1
~ Test_Klient_Quest_firstTalk = true
~ StartEvent("test_Event")
Nic mi nie dolega, podaj mi prosze pustą miksturę.
-> END
*Jestem Aseksualny
Dziękuję za twoją odpowiedź.
~ Test_Klient_Quest_var = 2
~ Test_Klient_Quest_firstTalk = true
~ StartEvent("test_Event")
Nic mi nie dolega, podaj mi prosze pustą miksturę.
-> END

=== Test_Klient_Quest_Stage02 ===
Cześć, nie wiem czy mnie pamiętasz, ale pytałem cię o twoje upodobania...
{ Test_Klient_Quest_var == 0:
    Powiedziałeś, że wolisz kobiety.
}

{ Test_Klient_Quest_var == 1:
    Powiedziałeś, że wolisz mężczyzn.
}

{ Test_Klient_Quest_var == 2:
    Powiedziałeś, że jesteś aseksualny.
}
Znów mi nic nie dolega, podaj mi pustą miksturę.
-> END 