VAR visited = false
VAR ReflectionAnswer = "..."
EXTERNAL VISITED_EFFECT(string)

=== start ===
# Village
"Do you want to continue the journey or stop here?"
*   "Continue" -> journey
*   "Stop" -> end_game

=== journey ===
# Village
"In front of you there is a fork in the road, which path do you choose?"
#Nara
+   "The quiet road" -> effect_absence 
+   "The road towards the ocean" -> effect_ocean
+   "The road with a strange heartbeat" -> effect_heartbeat
+   "The road that makes you smile" -> effect_smile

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
"If you stop moving for a moment, what would you notice?"
#Nara's Answer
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
"You decided to stop here. See you!"
-> END
