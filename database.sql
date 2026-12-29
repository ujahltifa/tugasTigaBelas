-- ==========================================================
-- TUGAS CRUD (EDIT & SOFT DELETE) - PEMROGRAMAN C# WINFORMS
-- Database: db_perpustakaan (3 Tabel Relasional)
-- ==========================================================
-- Catatan Konsep Soft Delete:
--   IsDeleted = 0  -> Data AKTIF (tampil di tabel aplikasi)
--   IsDeleted = 1  -> Data TERHAPUS secara lunak (disembunyikan)
--   DeletedAt      -> Waktu saat data di-soft delete (NULL jika aktif)
--   UpdatedAt      -> Waktu terakhir data diedit (NULL jika belum pernah diedit)
-- ==========================================================

-- 1. Buat dan pilih database
CREATE DATABASE IF NOT EXISTS db_perpustakaan;
USE db_perpustakaan;

-- 2. Reset tabel (hapus tabel anak dulu, baru tabel induk)
DROP TABLE IF EXISTS tb_peminjaman;
DROP TABLE IF EXISTS tb_anggota;
DROP TABLE IF EXISTS tb_buku;

-- ==========================================================
-- TABEL 1: MASTER BUKU
-- ==========================================================
CREATE TABLE tb_buku (
    KodeBuku VARCHAR(20) PRIMARY KEY,
    JudulBuku VARCHAR(120) NOT NULL,
    Pengarang VARCHAR(100) NOT NULL,
    Kategori VARCHAR(50) NOT NULL,
    TahunTerbit INT NOT NULL,
    StokBuku INT NOT NULL DEFAULT 0,
    UpdatedAt DATETIME NULL DEFAULT NULL,
    IsDeleted TINYINT(1) NOT NULL DEFAULT 0,
    DeletedAt DATETIME NULL DEFAULT NULL
);

-- ==========================================================
-- TABEL 2: MASTER ANGGOTA
-- ==========================================================
CREATE TABLE tb_anggota (
    KodeAnggota VARCHAR(20) PRIMARY KEY,
    NamaAnggota VARCHAR(100) NOT NULL,
    Kelas VARCHAR(30) NOT NULL,
    NoTelepon VARCHAR(20) NOT NULL,
    UpdatedAt DATETIME NULL DEFAULT NULL,
    IsDeleted TINYINT(1) NOT NULL DEFAULT 0,
    DeletedAt DATETIME NULL DEFAULT NULL
);

-- ==========================================================
-- TABEL 3: TRANSAKSI PEMINJAMAN (Penghubung tb_anggota & tb_buku)
-- ==========================================================
CREATE TABLE tb_peminjaman (
    IdPeminjaman INT AUTO_INCREMENT PRIMARY KEY,
    TanggalPinjam DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    TanggalKembali DATETIME NULL DEFAULT NULL,
    KodeAnggota VARCHAR(20) NOT NULL,
    KodeBuku VARCHAR(20) NOT NULL,
    JumlahPinjam INT NOT NULL DEFAULT 1,
    StatusPinjam VARCHAR(20) NOT NULL DEFAULT 'Dipinjam',
    UpdatedAt DATETIME NULL DEFAULT NULL,
    IsDeleted TINYINT(1) NOT NULL DEFAULT 0,
    DeletedAt DATETIME NULL DEFAULT NULL,
    CONSTRAINT fk_peminjaman_anggota
        FOREIGN KEY (KodeAnggota) REFERENCES tb_anggota(KodeAnggota)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_peminjaman_buku
        FOREIGN KEY (KodeBuku) REFERENCES tb_buku(KodeBuku)
        ON UPDATE CASCADE ON DELETE RESTRICT
);

-- ==========================================================
-- SEED DATA AWAL
-- Sengaja disediakan 1 data berstatus IsDeleted = 1 di tiap tabel
-- agar siswa bisa langsung menguji filter: WHERE IsDeleted = 0
-- ==========================================================

INSERT INTO tb_buku (KodeBuku, JudulBuku, Pengarang, Kategori, TahunTerbit, StokBuku, UpdatedAt, IsDeleted, DeletedAt) VALUES
('BK001', 'Pemrograman C# untuk Pemula', 'Andi Pratama', 'Pemrograman', 2024, 12, NULL, 0, NULL),
('BK002', 'Basis Data MySQL Praktis', 'Siti Rahmawati', 'Database', 2023, 8, NULL, 0, NULL),
('BK003', 'Logika & Algoritma Dasar', 'Budi Santoso', 'Algoritma', 2022, 15, NULL, 0, NULL),
('BK004', 'Desain UI Aplikasi Desktop', 'Rina Kusuma', 'Desain', 2025, 6, NULL, 0, NULL),
('BK005', 'Jaringan Komputer Dasar', 'Dedi Kurniawan', 'Jaringan', 2021, 10, NULL, 0, NULL),
('BK006', 'Buku Arsip Lama (Contoh Soft Delete)', 'Anonim', 'Arsip', 2015, 2, NULL, 1, '2026-12-01 08:00:00');

INSERT INTO tb_anggota (KodeAnggota, NamaAnggota, Kelas, NoTelepon, UpdatedAt, IsDeleted, DeletedAt) VALUES
('AGT001', 'Rizky Ramadhan', 'XI RPL 1', '081234567801', NULL, 0, NULL),
('AGT002', 'Nadia Putri', 'XI RPL 1', '081234567802', NULL, 0, NULL),
('AGT003', 'Fajar Nugroho', 'XI RPL 2', '081234567803', NULL, 0, NULL),
('AGT004', 'Dimas Alumni (Contoh Soft Delete)', 'XII RPL 1', '081234567804', NULL, 1, '2026-12-01 09:00:00');

INSERT INTO tb_peminjaman (TanggalPinjam, TanggalKembali, KodeAnggota, KodeBuku, JumlahPinjam, StatusPinjam, UpdatedAt, IsDeleted, DeletedAt) VALUES
('2026-12-10 08:30:00', NULL, 'AGT001', 'BK001', 1, 'Dipinjam', NULL, 0, NULL),
('2026-12-11 10:15:00', '2026-12-14 14:00:00', 'AGT002', 'BK002', 2, 'Dikembalikan', NULL, 0, NULL),
('2026-12-12 13:00:00', NULL, 'AGT003', 'BK003', 1, 'Dipinjam', NULL, 0, NULL),
('2026-12-05 09:00:00', '2026-12-07 11:00:00', 'AGT001', 'BK004', 1, 'Dikembalikan', NULL, 1, '2026-12-08 16:00:00');
