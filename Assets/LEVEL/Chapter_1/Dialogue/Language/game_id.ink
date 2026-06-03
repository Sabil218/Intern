VAR visited = false
VAR ReflectionAnswer = "..."
EXTERNAL VISITED_EFFECT(string)

=== start ===
# Village
"Apakah kamu ingin melanjutkan perjalanan atau berhenti?"
*   "Lanjutkan" -> journey
*   "Berhenti" -> end_game

=== journey ===
# Village
"Di depanmu ada jalan bercabang, mana yang kamu pilih?"
#Nara
+   "Jalan yang sepi" -> effect_absence 
+   "Jalan menuju lautan" -> effect_ocean
+   "Jalan dengan detak jantung aneh" -> effect_heartbeat
+   "Jalan yang membuatmu tersenyum" -> effect_smile

=== effect_absence ===
#Nara
~ VISITED_EFFECT("absence")
-> closing_question

=== effect_ocean ===
#Nara
~ VISITED_EFFECT("ocean")
-> closing_question

=== effect_heartbeat ===
#Nara
~ VISITED_EFFECT("heartbeat")
-> closing_question

=== effect_smile ===
#Nara
~ VISITED_EFFECT("smile")
-> closing_question

=== closing_question ===
#Village
"Jika kamu berhenti bergerak sejenak, apa yang akan kamu perhatikan?"
#Jawaban Nara
~ visited = true
-> DONE

=== reflection_echo ===
#Nara
"{ReflectionAnswer}"
-> reflection_cutscene

=== reflection_cutscene ===
#CUTSCENE_REFLECTION
-> END

=== end_game ===
#Village
"Kamu memutuskan untuk berhenti di sini. Sampai jumpa!"
-> END
