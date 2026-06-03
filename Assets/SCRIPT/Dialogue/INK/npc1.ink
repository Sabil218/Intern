=== npc1 ===
NPC1: Halo! Bisa tolong aku nggak?

+ [Bantu NPC1]
    ~ npc1Mood = "bantu"
    NPC1: Terima kasih banyak! Aku jadi senang.
    -> npc1_end

+ [Cuekin NPC1]
    ~ npc1Mood = "cuek"
    NPC1: Oh... ya sudah.
    -> npc1_end

=== npc1_end ===
-> END
