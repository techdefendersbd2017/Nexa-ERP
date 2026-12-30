# Billing System - চালু করার ধাপ

## ১. ডাটাবেজ
1. NexaMaster ডাটাবেজের Backup নিন।
2. SSMS-এ `SQL/01_BillingSystem.sql` চালান।

## ২. প্রজেক্ট ফাইল
ZIP প্রজেক্টের root ফোল্ডারে Extract করুন। এতে থাকা `Deahboard.aspx`, `Web.config`, `Nexa ERP.csproj`
যদি আপনার লোকাল কপিতে আরও নতুন পরিবর্তন থাকে, তাহলে এগুলো Replace না করে হাতে এই পরিবর্তন করুন:

- `Deahboard.aspx` - প্রথম লাইনের নিচে:
  `<%@ Register Src="~/ERPConfiguration/BillingSystem/BillingPopup.ascx" TagPrefix="nx" TagName="BillingPopup" %>`
- `Deahboard.aspx` - `</form>` এর ঠিক আগে:
  `<nx:BillingPopup runat="server" ID="billingPopup" />`
- `Web.config` - `<appSettings>` কে `<appSettings file="Billing.config">` করুন।
- Visual Studio-তে Show All Files চালু করে `ERPConfiguration/BillingSystem` ফোল্ডারে Include In Project দিন।

তারপর Build করুন।

## ৩. Email সেটিং
`Billing.config.example` কপি করে root-এ `Billing.config` নামে রাখুন এবং SMTP তথ্য দিন।
- Gmail হলে সাধারণ পাসওয়ার্ড নয়, App Password লাগবে।
- Port 587 ব্যবহার করুন (465 কাজ করবে না)।
- SMS আগের `AlphaSmsApiKey` দিয়েই যাবে।

## ৪. ব্যবহার (Developer ইউজার দিয়ে, মেনু: ERP Configuration > Billing System)
1. **Billing Settings** - কোম্পানির তথ্য, পেমেন্ট তথ্য, **PublicUrl** (যেমন `https://erp.example.com`), মেসেজ।
2. **Bill Type** - যেমন Monthly Service Charge ও Rate।
3. **Billing Client Setup** - Group অথবা Branch যুক্ত করুন, Email/Mobile/Due দিন।
4. **Bill Generate** - বিল তৈরি করলে Email (PDF সহ) ও SMS যায়।
5. **Bill List** - ডাউনলোড, আবার পাঠানো, বাতিল।
6. **Payment Receive** - পেমেন্ট দিলে পপআপ বন্ধ হয়ে যায়।
7. **Client Ledger** - হিসাব।

## ৫. টেস্ট
Developer ইউজারকে পপআপ দেখানো হয় না। একটি সাধারণ ইউজার দিয়ে লগইন করে দেখুন:
1. Due Date = আগামীকাল দিয়ে বিল করুন -> "বন্ধ করুন" বাটনসহ পপআপ।
2. একটি টেস্ট ক্লায়েন্টে গতকালের Due Date দিয়ে বিল করুন -> পপআপ বন্ধ করা যাবে না।
3. পুরো টাকা Payment Receive করুন -> পপআপ আর আসবে না।

## সীমাবদ্ধতা
- PDF ইংরেজিতে। iTextSharp 5 বাংলা ঠিকভাবে দেখাতে পারে না, তাই ক্লায়েন্টের নাম/ঠিকানা/বিল টাইপ বাংলায় হলে PDF-এ আসবে না।
- পপআপ শুধু ড্যাশবোর্ডে। কেউ সরাসরি কোনো পেজের URL দিলে বা ব্রাউজারের Developer Tools ব্যবহার করলে এড়াতে পারবে।
- বিল একটি করে জেনারেট হয় (সবার একসাথে নয়)।
- আগের `usp_Bill_Save` / `usp_Payment_Save` বদলানো হয়নি, তবে নতুন পেজ সেগুলো ব্যবহার করে না।
- `BillDownload.ashx` লিংক যার কাছে থাকবে সে লগইন ছাড়াই বিলটি ডাউনলোড করতে পারবে।
