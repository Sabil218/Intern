=== npc2 ===
{
    - npc1Mood == "bantu":
        NPC2: Wahh keren, kamu mau kuantar keliling desa ga?
        + [Iya, ayo!] 
            NPC2: Sip! Ayo kita mulai dari pasar dulu.
            -> npc2_end
        + [Maaf, aku nggak sempat] 
            NPC2: Oh, nggak apa-apa. Lain kali saja.
            -> npc2_end

    - npc1Mood == "cuek":
        NPC2: Kamu mending pergi aja dehh...
        + [Ya udah, pamit] 
            NPC2: Oke, hati-hati ya!
            -> npc2_end
        + [Tunggu, sebentar!] 
            NPC2: Hmm, baiklah, sebentar saja.
            -> npc2_end

    - else:
        NPC2: Halo! Sepertinya kamu belum ketemu NPC1 ya?
        + [Oh, belum] -> npc2_end
        + [Sudah ketemu] -> npc2_end
}

=== npc2_end ===
-> END
