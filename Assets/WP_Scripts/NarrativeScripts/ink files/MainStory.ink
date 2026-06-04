
INCLUDE NPCs/Pijak_NPC.ink
INCLUDE NPCs/Test_NPC_2.ink
INCLUDE NPCs/Human_NPC_Standard.ink
INCLUDE NPCs/Lizard_NPC_Standard.ink
INCLUDE NPCs/Orc_NPC_Standard.ink
INCLUDE NPCs/Elf_NPC_Standard.ink
INCLUDE NPCs/Dwarf_NPC_Standard.ink
INCLUDE NPCs/Halfling_NPC_Standard.ink
INCLUDE NPCs/FirstPrototype/JohnWillington.ink
INCLUDE NPCs/FirstPrototype/TomaszProblem.ink
INCLUDE NPCs/FirstPrototype/Test_Quest/TestKlient_quest.ink
INCLUDE NPCs/FirstPrototype/UrukHui.ink
INCLUDE NPCs/FirstPrototype/KamilRodz.ink
INCLUDE NPCs/FirstPrototype/KobiForest.ink
INCLUDE NPCs/FirstPrototype/KrasnoLud.ink
INCLUDE NPCs/FirstPrototype/LudKrasny.ink
INCLUDE NPCs/FirstPrototype/MornWood.ink
INCLUDE NPCs/FirstPrototype/StukuPuku.ink
INCLUDE NPCs/FirstPrototype/Szczur.ink
INCLUDE NPCs/FirstPrototype/Grzegorz.ink
INCLUDE NPCs/FirstPrototype/fRODO.ink
INCLUDE NPCs/FirstPrototype/Gimli.ink
INCLUDE NPCs/FirstPrototype/Legobór.ink
INCLUDE NPCs/FirstPrototype/Thrall.ink
INCLUDE NPCs/FirstPrototype/Mortimer.ink
INCLUDE NPCs/FirstPrototype/RadekKamion.ink

EXTERNAL StartEvent(eventName)

=== NPC_Test ===
Hi, my stomach hurts, and I am dizzy!
I need help! Can you help me?
-> menu
=menu
* How long have you felt bad?
    I don't know, maybe two months... ->menu
* Anything else?
    No, I don't think so. -> menu
*Tell me something about you?
    What do you want to know ->menu2
* Ok I know everything what I need!!
Great thank you in advanced. -> END

=menu2
*How old are you? 
    33 years old.->menu2
*What about your sex life? 
    Wtf?!->menu2
*That's all.
    ->menu