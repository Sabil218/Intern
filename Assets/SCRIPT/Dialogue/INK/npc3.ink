=== npc3 ===
{
    - npc1Mood == "bantu":
        NPC3: Wah, aku dengar kamu membantu NPC1. Hebat deh!
        + [Terima kasih!] 
            NPC3: Sama-sama, ayo kita lanjut keliling desa.
            -> npc3_end
        + [Ah, nggak apa-apa] 
            NPC3: Hehe, tetap keren kok.
            -> npc3_end

    - npc1Mood == "cuek":
        NPC3: Hmm, sepertinya kamu cuek sama NPC1 ya?
        + [Iya, maaf] 
            NPC3: Ah, ya sudah, lain kali jangan cuek ya.
            -> npc3_end
        + [Bukan maksudku] 
            NPC3: Baiklah, semoga lain kali lebih perhatian.
            -> npc3_end

    - else:
        NPC3: Halo! Kamu baru ketemu NPC1, ya?
        + [Iya, baru] 
            NPC3: Wah, semoga bisa membantu mereka lain kali.
            -> npc3_end
        + [Sudah ketemu] 
            NPC3: Bagus, semoga semuanya lancar.
            -> npc3_end
}

=== npc3_end ===
-> END
