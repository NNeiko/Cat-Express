# Cat Express — Ringkasan Implementasi 24/11/2026

## Gambaran Proyek

Cat Express adalah game 2D dengan karakter yang bergerak dan terbang untuk mengambil sampah, lalu mengantarkannya ke truk. Pemain perlu menghindari tabrakan dan menyelesaikan level secepat mungkin untuk mendapatkan hasil bintang.

**Alur permainan:** bergerak dan terbang → mengambil sampah → mengantarkan sampah ke truk → menyelesaikan level.

## Fitur yang Diimplementasikan

### Kontrol, gerakan, dan kamera

- Gerakan horizontal menggunakan input kiri/kanan; arah karakter mengikuti arah gerak.
- Pemain dapat terbang dengan menahan **Space**. Gerakan menggunakan Rigidbody2D, pengecekan tanah, dan batas kecepatan.
- Kamera mengikuti posisi pemain dengan offset di arah hadap, smoothing, serta opsi batas horizontal.

### Pengambilan dan pengantaran sampah

- Sampah dapat diambil melalui trigger ketika pemain menyentuhnya.
- Kapasitas inventori pemain dibatasi dan dapat dikonfigurasi. Setelah diambil, tampilan sampah berubah menjadi sprite kosong dan indikatornya disembunyikan.
- Drop zone pada truk menerima sampah dari inventori dan memperbarui penghitung UI.
- Pada konfigurasi **Level 1**, target truk adalah **3 sampah**. Mencapai target akan memicu kondisi menang.

### Nyawa dan tabrakan

- Tabrakan dengan objek bertag `Wall` memantulkan pemain dan mengurangi satu nyawa.
- Ikon hati menunjukkan sisa nyawa. Ketika nyawa habis, pemain dinonaktifkan dan panel kalah ditampilkan.
- Tabrakan juga dapat memicu efek kilat pada karakter, camera shake, dan hit-stop singkat.

### Waktu, hasil, dan UI

- Timer level menghitung waktu bermain dan menampilkannya dalam format menit:detik.
- Saat level selesai, sistem menghitung bintang dan memperbarui ikon bintang.
- Canvas prefab menyediakan elemen UI seperti timer, penghitung sampah, ikon hati, dan panel menang/kalah.

### Visual dan penyusunan level

- Efek **parallax** membuat latar bergerak dengan kecepatan berbeda dari kamera untuk memberi kesan kedalaman.
- Skrip `DropShadow` membuat bayangan sprite dan menempatkannya di belakang sprite utama.
- Aset pohon, rumput dan semak, awan, serta objek sampah dan tile palette digunakan untuk memperkaya lingkungan.
- Prefab untuk pemain, truk/drop zone, kamera, game manager, UI, grid, dan latar belakang mendukung penyusunan scene.
- Scene **Level_1** dibangun/diperbarui menggunakan aset dan prefab tersebut.

## Perubahan dalam Dua Minggu Terakhir

| Tanggal | Perubahan yang tercatat | Dampak |
|---|---|---|
| 16 Nov 2026 | Menambahkan skrip `DropShadow`, material bayangan dan sprite indikator; merapikan pengelolaan coroutine `FlashEffect`; memperbarui aset terkait. | Efek visual karakter/objek dan penanganan efek kilat lebih terkelola. |
| 16 Nov 2026 | Variabel dan inisialisasi stamina pada `PlayerMovement` dinonaktifkan sementara. | Sistem stamina belum menjadi bagian aktif dari permainan. |
| 22 Nov 2026 | Menambahkan prefab latar parallax, pemain, truk, kamera, game manager, UI, grid, dan objek sampah; menambah aset/tile pohon dan rumput; memperbarui scene level. | Komponen level dapat dirangkai sebagai prefab dan lingkungan Level 1 diperluas. |
| 24 Nov 2026 | Memperbarui scene `Level_1`, prefab latar, indikator, dan tile palette. | Penyusunan scene dan aset Level 1 disesuaikan kembali. |

## Skrip Utama

| Skrip | Tanggung jawab |
|---|---|
| `Assets/Script/PlayerMovement.cs` | Gerakan, terbang, deteksi tanah, inventori, dan animasi pemain. |
| `Assets/Script/CameraController.cs` | Mengikuti pemain, mengatur offset kamera, smoothing, dan batas horizontal. |
| `Assets/Script/TrashPick.cs` | Mengambil sampah dan memperbarui tampilannya. |
| `Assets/Script/DropZone.cs` | Menerima sampah di truk, memperbarui penghitung, dan memeriksa target menang. |
| `Assets/Script/PlayerBounce.cs` | Pantulan saat menabrak dinding, pengurangan nyawa, dan efek benturan. |
| `Assets/Script/GameManager.cs` | Timer, panel menang/kalah, dan perhitungan bintang. |
| `Assets/Script/OffScreenTargetIndikator.cs` | Menampilkan indikator untuk target yang berada di luar layar. |
| `Assets/Script/BackgroungController.cs` | Menggerakkan latar dengan efek parallax. |
| `Assets/Script/FlashEffect.cs` | Efek kilat pada sprite dan pengelolaan coroutine-nya. |
| `Assets/Script/DropShadow.cs` | Membuat bayangan sprite. |

## Catatan Status

- Pada Level 1, konfigurasi target pengantaran adalah 3 sampah.
- Ambang bintang Level 1 yang tersimpan adalah **3 bintang ≤ 90 detik**, **2 bintang ≤ 120 detik**, dan **1 bintang ≥ 150 detik**. Rentang **lebih dari 120 hingga kurang dari 150 detik** saat ini menghasilkan 0 bintang menurut logika `GameManager`; aturan ini perlu dikonfirmasi atau diperbaiki jika bukan hasil yang diinginkan.
- Sistem stamina masih dinonaktifkan di `PlayerMovement`.
- README ini menjelaskan implementasi yang terlihat pada sumber dan aset proyek; hasil Play Mode belum diverifikasi sebagai bagian dari pembaruan dokumentasi ini.

## Ringkasan Siap untuk PPT

> **Cat Express** adalah game 2D tentang mengumpulkan sampah menggunakan karakter yang dapat terbang. Pemain menghindari dinding, mengambil sampah, lalu mengantarkannya ke truk. Permainan dilengkapi kamera yang mengikuti pemain, sistem nyawa dan efek benturan, timer serta penilaian bintang, indikator target di luar layar, UI permainan, dan latar parallax. Dalam pembaruan 10–24 November 2026, proyek menambahkan efek bayangan dan aset lingkungan, membuat prefab untuk komponen utama, serta memperbarui penyusunan scene Level 1.

### Urutan slide yang disarankan

1. **Konsep permainan:** tujuan dan alur mengambil serta mengantar sampah.
2. **Kontrol dan mekanik:** gerakan, terbang, kapasitas inventori, dan target truk.
3. **Tantangan dan penilaian:** tabrakan, nyawa, timer, dan bintang.
4. **Visual dan teknis:** parallax, bayangan, UI, prefab, dan komponen Unity.
5. **Perkembangan terbaru:** perubahan pada 16, 22, dan 24 November 2026 serta pekerjaan lanjutan.
