-> start

=== start ===
# speaker: NPC
Halo.
Apa ada yang bisa saya bantu?

+ Oh, Tidak ada
    # speaker: Player
    Saya hanya sedang berkeliling.
    -> no

+ Saya tersesat
    # speaker: Player
    Apakah kamu bisa menunjukkan arah?
    -> lost


=== no ===
# speaker: NPC
Apakah kamu yakin tidak butuh bantuan?

+ Iya, saya baik-baik saja
    # speaker: Player
    Iya, saya hanya berjalan-jalan.
    -> END

+ Sebenarnya saya tersesat
    # speaker: Player
    -> lost


=== lost ===
# speaker: NPC
Kalau kamu tersesat,
ikuti jalan menuju timur.
-> END