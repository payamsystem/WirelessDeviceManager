# Wireless Device Manager

ابزار سبک ویندوز برای دیدن و بررسی اولیه دانگل‌ها و دستگاه‌های HID؛ بدون نصب درایور و بدون دست‌کاری سخت‌افزار.

## امکانات فعلی

- نمایش رابط‌های HID متصل به ویندوز
- نمایش نام، سازنده، وضعیت، VID، PID و شناسه دستگاه
- جست‌وجو بر اساس نام، سازنده، VID، PID یا شناسه دستگاه
- کپی شناسه دستگاه انتخاب‌شده
- خروجی گزارش JSON
- فایل اجرایی مستقل Windows x64 از طریق GitHub Actions

## ساخت دستی

روی Windows با .NET 10 SDK:

```powershell
dotnet restore .\src\WirelessDeviceManager\WirelessDeviceManager.csproj
dotnet build .\src\WirelessDeviceManager\WirelessDeviceManager.csproj -c Release
```

برای دریافت فایل اجرایی مستقل، از بخش Actions مخزن آخرین اجرای موفق «Build Windows app» را باز و artifact با نام `WirelessDeviceManager-win-x64` را دریافت کنید.

## محدودیت‌ها و ایمنی

- فهرست فعلی رابط‌های HID ویندوز است؛ هر ردیف الزاماً یک دانگل فیزیکی نیست.
- این نسخه هنوز descriptor و قابلیت‌های کامل HID را نمی‌خواند و رابط‌ها را بر اساس والد USB گروه‌بندی نمی‌کند.
- Pairing عمومی برای همه دانگل‌ها قابل تضمین نیست.
- برنامه هیچ درایوری نصب نمی‌کند، هیچ Output/Feature Report نمی‌فرستد و firmware یا EEPROM را تغییر نمی‌دهد.
- ساخت موفق در CI به معنی آزمایش روی همه موس‌ها و دانگل‌های واقعی نیست.
