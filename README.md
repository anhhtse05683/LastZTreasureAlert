# Last Z Treasure Alert (Prototype)

Tool WinForms de canh bao khi co dau hieu "Kho Bau" trong Last Z bang cach so khop hinh anh tren man hinh.

## Tinh nang

- Chon `vung chat` va `vung icon truc thang` bang thao tac keo chuot.
- Chup template ngay tren man hinh game.
- Quet dinh ky va tinh do giong (similarity score).
- Bao dong bang am thanh + Windows toast notification.
- Cooldown de tranh bao lap.

## Cai dat

1. Cai .NET SDK 8: <https://dotnet.microsoft.com/download/dotnet/8.0>
2. Mo PowerShell tai thu muc nay.
3. Chay:

```powershell
dotnet restore
dotnet run
```

## Cach dung nhanh

1. Mo game o dung bo cuc UI ma ban thuong dung.
2. Bam **Chon vung chat** va keo chuot khoanh vung dong chat co thong bao kho bau.
3. Bam **Chon vung icon truc thang** va khoanh vung icon ngoai UI.
4. Khi kho bau dang hien tren man hinh, bam **Chup template tu vung da chon**.
5. Bam **Bat dau quet**.

## Luu y de nhan dien on dinh

- Neu giao dien thay doi (scale, mau, do sang), chup lai template.
- Vung chon nen sat noi dung can theo doi, khong chua qua nhieu thanh phan dong.
- Co the tinh chinh:
  - `Chat thr.` va `Icon thr.`: tang len de giam false positive, giam xuong de nhay hon.
  - `Interval`: 700-1200ms la hop ly.
  - `Cooldown`: 15-30s de tranh bao dong lien tuc.

## Ghi chu

Prototype nay dung image matching (khong can quet memory game).
