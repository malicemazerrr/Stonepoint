# STONEPOINT — Lacak Progres Proyekmu

Aplikasi desktop berbasis **C# Windows Forms** untuk mencatat dan membagikan progres pekerjaan berbasis proyek (seperti komisi desain, ilustrasi, motion graphics, editing video, atau jasa lain yang dibayar per proyek), lengkap dengan transparansi tahapan pengerjaan, bukti foto/tautan, serta catatan pembayaran.

## Informasi Proyek & Mata Kuliah

| Atribut | Keterangan |
| :--- | :--- |
| **Tugas** | Pemrograman Lanjut (C# Windows Forms) |
| **Kelas** | [Isi kelas] |
| **Dosen** | [Isi nama dosen] |
| **Kelompok** | [Isi nama/nomor kelompok] |
| **Tahap** | UTS (ERD, desain UI, dan front end) |

---

## 1. Tentang Aplikasi

**Stonepoint** bukan tempat mencari klien atau *marketplace*, melainkan aplikasi pelacak progres proyek. Pemilik proyek mencatat tahapan pengerjaan, bukti progres, dan catatan pembayaran, sedangkan klien dapat melihat progresnya secara transparan tanpa harus bertanya berulang kali lewat chat.

---

## 2. Latar Belakang

Banyak penyedia jasa berbasis proyek masih mencatat pesanan di chat, catatan lepas, atau Excel. Kondisi tersebut membuat alur kerja kurang jelas bagi klien, status pembayaran mudah terlewat, dan pemilik proyek sering harus menjawab pertanyaan berulang seperti *"sudah sampai mana?"*. Stonepoint menyatukan catatan proyek, progres, dan pembayaran dalam satu aplikasi desktop.

---

## 3. Pengguna dan Peran

Semua pengguna menggunakan jenis akun yang sama, dan peran ditentukan **per proyek** (bukan per akun). Satu akun dapat berperan sebagai **Pemilik** pada satu proyek sekaligus **Penonton** pada proyek lainnya.

* **Pemilik:** Membuat proyek, mengubah data proyek, menambah update progres, mencatat pembayaran, dan membaca komentar.
* **Penonton:** Bergabung ke proyek menggunakan **kode unik (8 karakter)**. Hanya dapat melihat data proyek (*read-only*) dan menulis komentar.

---

## 4. Fitur

### Akun
* Daftar akun (`nama`, `username`, `email`, `password`)
* Login
* Lupa password: pengiriman kode 6 digit ke email dengan masa berlaku 10 menit, fitur kirim ulang, batas percobaan, lalu pembuatan password baru
* Halaman Akun: ubah nama dan email, serta ganti password
* Keluar (*logout*)

### Dashboard
* Dua daftar berbentuk kartu: **Proyek Saya** dan **Proyek yang Dibagikan**
* Tombol **Gabung Proyek** (memasukkan kode unik)
* Tombol **Proyek Baru**
* Ekspor rekap proyek ke CSV atau Excel (khusus pada **Proyek Saya**)

### Proyek
* Tambah, lihat, ubah, dan hapus proyek
* *Timeline* progres (judul tahap, detail, tanggal, foto bukti, dan link bukti opsional)
* Catat pembayaran (DP dan pelunasan, dilengkapi foto bukti)
* Ringkasan total biaya, jumlah sudah dibayar, dan sisa tagihan
* Komentar dari penonton untuk pemilik

---

## 5. Yang Tidak Termasuk

* Pencarian klien atau *marketplace*
* Pembayaran uang sungguhan (pembayaran hanya dicatat)
* Tombol *Approve* / *Request Revisi* (interaksi cukup melalui komentar)
* Foto profil serta menu pengaturan/notifikasi
* Status proyek *"dibatalkan"* (status proyek hanya **Berjalan** dan **Selesai**)
* Pengingat *deadline* dan batas slot proyek aktif
* Tampilan web untuk klien (direncanakan sebagai pengembangan lanjutan)

---

## 6. Teknologi

* **Bahasa / Platform:** C# Windows Forms (.NET)
* **Database:** SQL Server Express
* **Desain UI:** Figma (*wireframe*)
* **ERD:** SQL Server Express
* **Library (rencana):**
  * *Class library* untuk koneksi database dan fungsi CRUD
  * **ClosedXML** untuk ekspor Excel (`.xlsx`)
  * **SMTP** bawaan C# untuk pengiriman kode *reset password*

---

## 7. Aturan Validasi

* Password minimal 8 karakter
* Username dan email harus unik
* Format email harus valid
* *Deadline* wajib diisi
* Kode unik proyek terdiri dari 8 karakter dan tidak boleh kembar
* Foto bukti hanya mendukung format **JPG** atau **PNG**; video dibagikan melalui tautan (*link*)
* Penonton tidak dapat mengubah data proyek

---

## 8. Layar Aplikasi

1. Login
2. Daftar
3. Lupa Password (3 langkah: email, kode, password baru)
4. Dashboard (**Proyek Saya**, **Proyek yang Dibagikan**)
5. Tambah/Ubah Proyek
6. Detail Proyek (tampilan pemilik dan penonton)
7. Update Progres
8. Catat Pembayaran
9. Gabung Proyek
10. Akun
11. Ekspor Data
12. Pop-up konfirmasi (hapus proyek, keluar)

---

## 9. Tim dan Pembagian Tugas

| Nama | NIM | Peran / Pembagian Tugas |
| :--- | :--- | :--- |
| **Renna** (Ketua/PM) | `25.11.6516` | Desain Figma, ERD, ringkasan fungsi dan pengguna, koordinasi, penggabungan laporan |
| **Izal** | `25.11.6537` | Database, *backend*, *class library* |
| **Iqbal** | `25.11.6495` | *Front end* Windows Forms, lalu membantu *backend* |
| **Cia** | `25.11.6496` | *Front end* Windows Forms dan laporan |

---

## 10. Status Pengerjaan

* **UTS:** ERD, desain UI (*wireframe*), *front end* Windows Forms
* **Setelah UTS:** *Backend* (koneksi database, login, peran per proyek, kode unik, pembayaran, ekspor, lupa password)