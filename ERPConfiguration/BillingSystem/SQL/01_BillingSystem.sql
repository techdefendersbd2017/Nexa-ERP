/* ===================================================================
   Nexa ERP - Billing System  (NexaMaster ডাটাবেজে চালান)
   - আগের টেবিল/প্রসিডিউর মোছে না। শুধু নতুন যোগ করে।
   - একাধিকবার চালানো নিরাপদ। চালানোর আগে Backup নিন।
   =================================================================== */
USE [NexaMaster]
GO
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
IF OBJECT_ID('dbo.Bill_Master') IS NULL OR OBJECT_ID('dbo.Payment_Receive') IS NULL
   OR OBJECT_ID('dbo.Client_Billing_Setup') IS NULL OR OBJECT_ID('dbo.Bill_Type') IS NULL OR TYPE_ID('dbo.BillItemType') IS NULL
BEGIN
    RAISERROR(N'আগের বিলিং টেবিল (Client_Billing_Setup / Bill_Master / Payment_Receive / Bill_Type / BillItemType) পাওয়া যায়নি।', 16, 1);
    SET NOEXEC ON;
END
GO

/* ---------- ১) বিল গ্রহীতা: Group অথবা Branch ---------- */
IF OBJECT_ID('dbo.Billing_Client') IS NULL
CREATE TABLE dbo.Billing_Client(
    Client_ID           INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Client_Type         CHAR(1) NOT NULL,                 -- G = Group, B = Branch
    Group_ID            INT NOT NULL REFERENCES dbo.Group_Information(Group_ID),
    Branch_ID           INT NULL REFERENCES dbo.Branch_Information(Branch_ID),
    Billing_Email       NVARCHAR(300) NULL,
    Billing_Mobile      NVARCHAR(50) NULL,
    Opening_Balance     DECIMAL(18,2) NOT NULL DEFAULT 0,
    Opening_Date        DATE NOT NULL DEFAULT CONVERT(date, GETDATE()),
    Due_Days            INT NOT NULL DEFAULT 7 CHECK (Due_Days >= 0),
    Grace_Days          INT NOT NULL DEFAULT 0 CHECK (Grace_Days >= 0),
    Popup_Enabled       BIT NOT NULL DEFAULT 1,
    Close_Allowed_Until DATE NULL,
    Is_Active           BIT NOT NULL DEFAULT 1,
    CONSTRAINT CK_Billing_Client_Type CHECK ((Client_Type='G' AND Branch_ID IS NULL) OR (Client_Type='B' AND Branch_ID IS NOT NULL)),
    CONSTRAINT UQ_Billing_Client UNIQUE (Client_Type, Group_ID, Branch_ID)
)
GO
IF COL_LENGTH('dbo.Bill_Master','Client_ID') IS NULL ALTER TABLE dbo.Bill_Master ADD Client_ID INT NULL;
IF COL_LENGTH('dbo.Bill_Master','Bill_Period') IS NULL ALTER TABLE dbo.Bill_Master ADD Bill_Period NVARCHAR(60) NULL;
IF COL_LENGTH('dbo.Payment_Receive','Client_ID') IS NULL ALTER TABLE dbo.Payment_Receive ADD Client_ID INT NULL;
GO
/* আগের Group ভিত্তিক ডাটা থাকলে নতুন কাঠামোতে যুক্ত করা */
INSERT dbo.Billing_Client(Client_Type, Group_ID, Opening_Balance, Opening_Date, Grace_Days)
SELECT 'G', g.Group_ID, ISNULL(s.Opening_Balance,0), ISNULL(s.Opening_Date, CONVERT(date,GETDATE())), ISNULL(s.Grace_Days,0)
FROM dbo.Group_Information g
LEFT JOIN dbo.Client_Billing_Setup s ON s.Group_ID = g.Group_ID
WHERE (s.Group_ID IS NOT NULL
       OR EXISTS (SELECT 1 FROM dbo.Bill_Master b WHERE b.Group_ID=g.Group_ID AND b.Client_ID IS NULL)
       OR EXISTS (SELECT 1 FROM dbo.Payment_Receive p WHERE p.Group_ID=g.Group_ID AND p.Client_ID IS NULL))
  AND NOT EXISTS (SELECT 1 FROM dbo.Billing_Client c WHERE c.Group_ID=g.Group_ID);
GO
UPDATE b SET Client_ID=c.Client_ID FROM dbo.Bill_Master b
JOIN dbo.Billing_Client c ON c.Client_Type='G' AND c.Group_ID=b.Group_ID WHERE b.Client_ID IS NULL;
UPDATE p SET Client_ID=c.Client_ID FROM dbo.Payment_Receive p
JOIN dbo.Billing_Client c ON c.Client_Type='G' AND c.Group_ID=p.Group_ID WHERE p.Client_ID IS NULL;
GO

/* ---------- ২) সেটিং ও পাঠানোর লগ ---------- */
IF OBJECT_ID('dbo.Billing_Setting') IS NULL
CREATE TABLE dbo.Billing_Setting(
    Setting_Key   VARCHAR(50) NOT NULL PRIMARY KEY,
    Setting_Value NVARCHAR(1000) NOT NULL
)
GO
INSERT dbo.Billing_Setting(Setting_Key, Setting_Value)
SELECT v.k, v.v FROM (VALUES
 ('IssuerName',     N'Tech Defenders BD'),
 ('IssuerAddress',  N''),
 ('IssuerPhone',    N''),
 ('IssuerEmail',    N''),
 ('PaymentInfo',    N''),
 ('PublicUrl',      N''),
 ('DaysBefore',     N'2'),
 ('PopupMessage',   N'আপনার সফটওয়্যার বিল পরিশোধের তারিখ কাছে চলে এসেছে। অনুগ্রহ করে সময়মতো পরিশোধ করুন।'),
 ('OverdueMessage', N'আপনার বিল পরিশোধের তারিখ পার হয়ে গেছে। বিল পরিশোধ করে আমাদের সাথে যোগাযোগ করুন।'),
 ('SmsText',        N'{Client}: বিল {BillNo}, মোট {Amount} টাকা, শেষ তারিখ {DueDate}। {Link}'),
 ('EmailText',      N'প্রিয় {Client},
আপনার বিল {BillNo} তৈরি হয়েছে। মোট পরিশোধযোগ্য {Amount} টাকা, শেষ তারিখ {DueDate}।
বিলের PDF সংযুক্ত করা হলো। ডাউনলোড: {Link}
ধন্যবাদ।')
) v(k,v)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Billing_Setting s WHERE s.Setting_Key=v.k);
GO
IF OBJECT_ID('dbo.Billing_Send_Log') IS NULL
CREATE TABLE dbo.Billing_Send_Log(
    Log_ID   INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Bill_ID  INT NOT NULL,
    Channel  VARCHAR(10) NOT NULL,
    Sent_To  NVARCHAR(300) NULL,
    Is_Sent  BIT NOT NULL,
    Message  NVARCHAR(500) NULL,
    Sent_At  DATETIME NOT NULL DEFAULT GETDATE()
)
GO

/* ---------- ৩) View ও Function ---------- */
CREATE OR ALTER VIEW dbo.vw_Billing_Client AS
SELECT c.*,
       CASE WHEN c.Client_Type='B' THEN b.Branch_Name ELSE g.Group_Name END AS Client_Name,
       CASE WHEN c.Client_Type='B' THEN b.Address ELSE g.Address END AS Client_Address,
       COALESCE(NULLIF(c.Billing_Email,''),  CASE WHEN c.Client_Type='B' THEN b.E_Mail ELSE g.E_Mail END) AS Send_Email,
       COALESCE(NULLIF(c.Billing_Mobile,''), CASE WHEN c.Client_Type='B' THEN b.Phone_No ELSE g.Phone_No END) AS Send_Mobile
FROM dbo.Billing_Client c
JOIN dbo.Group_Information g ON g.Group_ID=c.Group_ID
LEFT JOIN dbo.Branch_Information b ON b.Branch_ID=c.Branch_ID
GO
CREATE OR ALTER VIEW dbo.vw_Billing_Ledger AS
    SELECT Client_ID, Opening_Date AS Entry_Date, 1 AS Sort_No, 0 AS Ref_ID,
           CAST(N'শুরুর বকেয়া' AS NVARCHAR(300)) AS Particulars,
           CAST(CASE WHEN Opening_Balance > 0 THEN Opening_Balance ELSE 0 END AS DECIMAL(18,2)) AS Debit,
           CAST(CASE WHEN Opening_Balance < 0 THEN -Opening_Balance ELSE 0 END AS DECIMAL(18,2)) AS Credit
    FROM dbo.Billing_Client WHERE Opening_Balance <> 0
    UNION ALL
    SELECT Client_ID, Bill_Date, 2, Bill_ID, CAST(CONCAT(Bill_No, N' ', Bill_Period) AS NVARCHAR(300)), Current_Amount, 0
    FROM dbo.Bill_Master WHERE Is_Cancelled = 0 AND Client_ID IS NOT NULL
    UNION ALL
    SELECT Client_ID, Payment_Date, 3, Payment_ID,
           CAST(CONCAT(N'পেমেন্ট ', Payment_Method, N' ', Reference_No) AS NVARCHAR(300)), 0, Amount
    FROM dbo.Payment_Receive WHERE Is_Cancelled = 0 AND Client_ID IS NOT NULL
GO
/* সবচেয়ে পুরোনো অপরিশোধিত দেনা (পেমেন্ট আগে পুরোনো দেনায় সমন্বয় হয়) */
CREATE OR ALTER FUNCTION dbo.fn_Billing_Due(@Client_ID INT)
RETURNS TABLE AS RETURN
(
    WITH Paid AS (SELECT ISNULL(SUM(Credit),0) AS Paid FROM dbo.vw_Billing_Ledger WHERE Client_ID=@Client_ID),
    Debt AS (
        SELECT 0 AS Bill_ID, Opening_Date AS Due_Date, Opening_Balance AS Amount
        FROM dbo.Billing_Client WHERE Client_ID=@Client_ID AND Opening_Balance > 0
        UNION ALL
        SELECT Bill_ID, Due_Date, Current_Amount FROM dbo.Bill_Master WHERE Client_ID=@Client_ID AND Is_Cancelled=0
    ),
    Run AS (SELECT Bill_ID, Due_Date, SUM(Amount) OVER (ORDER BY Due_Date, Bill_ID ROWS UNBOUNDED PRECEDING) AS Cum FROM Debt)
    SELECT TOP (1) r.Due_Date,
           (SELECT ISNULL(SUM(Debit-Credit),0) FROM dbo.vw_Billing_Ledger WHERE Client_ID=@Client_ID) AS Balance
    FROM Run r CROSS JOIN Paid p
    WHERE r.Cum > p.Paid
    ORDER BY r.Due_Date, r.Bill_ID
)
GO

/* ---------- ৪) Stored Procedure ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Billing_Client_Save
    @Client_ID INT, @Client_Type CHAR(1), @Ref_ID INT,
    @Billing_Email NVARCHAR(300), @Billing_Mobile NVARCHAR(50),
    @Opening_Balance DECIMAL(18,2), @Opening_Date DATE, @Due_Days INT, @Grace_Days INT,
    @Popup_Enabled BIT, @Close_Allowed_Until DATE = NULL, @Is_Active BIT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Group_ID INT, @Branch_ID INT;
    IF @Client_ID > 0   -- পুরোনো রেকর্ডে Group/Branch বদলানো যাবে না
        SELECT @Client_Type=Client_Type, @Group_ID=Group_ID, @Branch_ID=Branch_ID FROM dbo.Billing_Client WHERE Client_ID=@Client_ID;
    ELSE IF @Client_Type='B'
        SELECT @Group_ID=Group_ID, @Branch_ID=Branch_ID FROM dbo.Branch_Information WHERE Branch_ID=@Ref_ID;
    ELSE
        SELECT @Group_ID=Group_ID FROM dbo.Group_Information WHERE Group_ID=@Ref_ID;

    IF @Group_ID IS NULL THROW 50010, N'Group/Branch পাওয়া যায়নি।', 1;

    IF @Is_Active=1 AND EXISTS (SELECT 1 FROM dbo.Billing_Client WHERE Is_Active=1 AND Group_ID=@Group_ID
                                AND Client_ID<>@Client_ID AND Client_Type<>@Client_Type)
        THROW 50011, N'একই Group এবং তার Branch দুটোতেই বিল চালু রাখা যাবে না (ডাবল বিল হবে)।', 1;

    IF @Client_ID > 0
        UPDATE dbo.Billing_Client SET Billing_Email=@Billing_Email, Billing_Mobile=@Billing_Mobile,
            Opening_Balance=@Opening_Balance, Opening_Date=@Opening_Date, Due_Days=@Due_Days, Grace_Days=@Grace_Days,
            Popup_Enabled=@Popup_Enabled, Close_Allowed_Until=@Close_Allowed_Until, Is_Active=@Is_Active
        WHERE Client_ID=@Client_ID;
    ELSE
    BEGIN
        IF EXISTS (SELECT 1 FROM dbo.Billing_Client WHERE Client_Type=@Client_Type AND Group_ID=@Group_ID
                   AND ISNULL(Branch_ID,0)=ISNULL(@Branch_ID,0))
            THROW 50012, N'এটি আগেই যুক্ত আছে। তালিকা থেকে Select করে পরিবর্তন করুন।', 1;
        INSERT dbo.Billing_Client(Client_Type, Group_ID, Branch_ID, Billing_Email, Billing_Mobile, Opening_Balance,
            Opening_Date, Due_Days, Grace_Days, Popup_Enabled, Close_Allowed_Until, Is_Active)
        VALUES(@Client_Type, @Group_ID, @Branch_ID, @Billing_Email, @Billing_Mobile, @Opening_Balance,
            @Opening_Date, @Due_Days, @Grace_Days, @Popup_Enabled, @Close_Allowed_Until, @Is_Active);
    END
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Billing_Bill_Save
    @Client_ID INT, @Bill_Period NVARCHAR(60), @Bill_Date DATE, @Due_Date DATE, @Remarks NVARCHAR(300) = NULL,
    @Created_By INT, @Items dbo.BillItemType READONLY
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    IF NOT EXISTS (SELECT 1 FROM @Items) THROW 50002, N'অন্তত একটি বিল আইটেম দিন।', 1;
    IF @Due_Date < @Bill_Date THROW 50013, N'Due Date বিলের তারিখের আগে হতে পারবে না।', 1;

    DECLARE @Group_ID INT = (SELECT Group_ID FROM dbo.Billing_Client WHERE Client_ID=@Client_ID AND Is_Active=1);
    IF @Group_ID IS NULL THROW 50003, N'ক্লায়েন্ট পাওয়া যায়নি বা Inactive।', 1;

    BEGIN TRAN;
    DECLARE @res NVARCHAR(100) = CONCAT('Billing-', @Client_ID), @lock INT;
    EXEC @lock = sp_getapplock @Resource=@res, @LockMode='Exclusive', @LockTimeout=10000;
    IF @lock < 0 THROW 50004, N'আবার চেষ্টা করুন।', 1;

    IF EXISTS (SELECT 1 FROM dbo.Bill_Master WHERE Client_ID=@Client_ID AND Bill_Period=@Bill_Period AND Is_Cancelled=0)
        THROW 50014, N'এই Period-এর বিল আগেই তৈরি হয়েছে।', 1;

    DECLARE @Prev DECIMAL(18,2) = (SELECT ISNULL(SUM(Debit-Credit),0) FROM dbo.vw_Billing_Ledger WHERE Client_ID=@Client_ID);

    INSERT dbo.Bill_Master(Group_ID, Client_ID, Bill_Period, Bill_Date, Due_Date, Previous_Due, Current_Amount, Remarks, Created_By)
    SELECT @Group_ID, @Client_ID, @Bill_Period, @Bill_Date, @Due_Date, @Prev, SUM(CAST(Qty*Rate AS DECIMAL(18,2))), @Remarks, @Created_By
    FROM @Items;

    DECLARE @Bill_ID INT = SCOPE_IDENTITY();
    INSERT dbo.Bill_Detail(Bill_ID, BillType_ID, Description, Qty, Rate)
    SELECT @Bill_ID, BillType_ID, Description, Qty, Rate FROM @Items;
    COMMIT;

    SELECT @Bill_ID;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Billing_Payment_Save
    @Client_ID INT, @Payment_Date DATE, @Amount DECIMAL(18,2), @Payment_Method NVARCHAR(50),
    @Reference_No NVARCHAR(100), @Remarks NVARCHAR(300), @Created_By INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Group_ID INT = (SELECT Group_ID FROM dbo.Billing_Client WHERE Client_ID=@Client_ID);
    IF @Group_ID IS NULL THROW 50003, N'ক্লায়েন্ট পাওয়া যায়নি।', 1;
    IF @Amount <= 0 THROW 50015, N'টাকার পরিমাণ ০ এর বেশি হতে হবে।', 1;
    IF @Reference_No <> '' AND EXISTS (SELECT 1 FROM dbo.Payment_Receive WHERE Client_ID=@Client_ID
            AND Reference_No=@Reference_No AND Is_Cancelled=0)
        THROW 50016, N'এই Reference No দিয়ে পেমেন্ট আগেই নেওয়া হয়েছে।', 1;

    INSERT dbo.Payment_Receive(Group_ID, Client_ID, Payment_Date, Amount, Payment_Method, Reference_No, Remarks, Created_By)
    VALUES(@Group_ID, @Client_ID, @Payment_Date, @Amount, @Payment_Method, @Reference_No, @Remarks, @Created_By);
END
GO
/* লগইন করা ব্রাঞ্চের জন্য পপআপ (ব্রাঞ্চ নিজে বা তার Group বিল গ্রহীতা) */
CREATE OR ALTER PROCEDURE dbo.sp_Billing_Popup @Branch_ID INT, @Today DATE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @DaysBefore INT = ISNULL(TRY_CONVERT(int, (SELECT Setting_Value FROM dbo.Billing_Setting WHERE Setting_Key='DaysBefore')), 2);

    SELECT TOP (1) v.Client_Name, d.Due_Date, d.Balance,
           CAST(CASE WHEN @Today > DATEADD(DAY, c.Grace_Days, d.Due_Date)
                      AND (c.Close_Allowed_Until IS NULL OR c.Close_Allowed_Until < @Today)
                     THEN 1 ELSE 0 END AS BIT) AS Is_Locked,
           (SELECT TOP (1) Download_Token FROM dbo.Bill_Master
            WHERE Client_ID=c.Client_ID AND Is_Cancelled=0 ORDER BY Bill_ID DESC) AS Download_Token
    FROM dbo.Branch_Information br
    JOIN dbo.Billing_Client c ON c.Is_Active=1 AND c.Popup_Enabled=1
         AND ((c.Client_Type='B' AND c.Branch_ID=br.Branch_ID) OR (c.Client_Type='G' AND c.Group_ID=br.Group_ID))
    JOIN dbo.vw_Billing_Client v ON v.Client_ID=c.Client_ID
    CROSS APPLY dbo.fn_Billing_Due(c.Client_ID) d
    WHERE br.Branch_ID=@Branch_ID AND d.Balance > 0 AND DATEADD(DAY, -@DaysBefore, d.Due_Date) <= @Today
    ORDER BY d.Due_Date;
END
GO

/* ---------- ৫) মেনুতে পেজ যোগ (ERP Configuration মডিউলের ভিতরে) ---------- */
DECLARE @Module INT = (SELECT TOP 1 TRY_CONVERT(int, Module_ID) FROM dbo.Form_Information WHERE Form_Url LIKE '%FormEntry.aspx%');
IF @Module IS NULL
    PRINT N'FormEntry.aspx পাওয়া যায়নি - মেনু হাতে যোগ করুন (Menu Entry / Form Entry পেজ থেকে)।';
ELSE
BEGIN
    DECLARE @Menu INT = (SELECT TOP 1 Menu_ID FROM dbo.Menu_Information WHERE Menu_Name='Billing System' AND TRY_CONVERT(int,Module_ID)=@Module);
    IF @Menu IS NULL
    BEGIN
        SELECT @Menu = ISNULL(MAX(Menu_ID),0)+1 FROM dbo.Menu_Information;
        INSERT dbo.Menu_Information(Menu_ID, Module_ID, Menu_Name, Menu_description, Is_Active, Icon_Class, SortingNo)
        VALUES(@Menu, @Module, 'Billing System', 'Billing System', 1, 'bi bi-receipt', 90);
    END

    DECLARE @F TABLE(Sort INT, Name VARCHAR(100), Page VARCHAR(100), Icon VARCHAR(100));
    INSERT @F VALUES (1,'Billing Client Setup','BillingSetup','bi bi-person-gear'),
                     (2,'Bill Type','BillType','bi bi-tags'),
                     (3,'Bill Generate','BillGenerate','bi bi-file-earmark-plus'),
                     (4,'Bill List','BillList','bi bi-card-list'),
                     (5,'Payment Receive','PaymentReceive','bi bi-cash-coin'),
                     (6,'Client Ledger','ClientLedger','bi bi-journal-text'),
                     (7,'Billing Settings','BillingSettings','bi bi-gear');

    DECLARE @Base BIGINT = (SELECT ISNULL(MAX(Form_ID),0) FROM dbo.Form_Information);
    INSERT dbo.Form_Information(Form_ID, Module_ID, Menu_ID, Form_Name, Menu_description, Is_Active, Form_Url, Icon_Class, WorkingStage, WorkUnder, SortingNo)
    SELECT @Base + Sort, @Module, @Menu, Name, Name, 1, 'ERPConfiguration/BillingSystem/' + Page + '.aspx', Icon, 'Complete', '', Sort
    FROM @F f
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Form_Information x WHERE x.Form_Url = 'ERPConfiguration/BillingSystem/' + f.Page + '.aspx');

    /* ডেভেলপার ইউজার যেন দেখতে পায় (অন্য ইউজার পেজ খুলতে পারবে না) */
    INSERT dbo.Branch_Form_Permission(Branch_ID, Form_ID, Created_By, Created_At)
    SELECT b.Branch_ID, f.Form_ID, ISNULL((SELECT TOP 1 User_ID FROM dbo.Developer_User WHERE Is_Active=1),0), GETDATE()
    FROM dbo.Branch_Information b
    JOIN dbo.Form_Information f ON f.Form_Url LIKE 'ERPConfiguration/BillingSystem/%'
    WHERE b.Is_Active=1
      AND NOT EXISTS (SELECT 1 FROM dbo.Branch_Form_Permission p WHERE p.Branch_ID=b.Branch_ID AND p.Form_ID=f.Form_ID);
END
GO
SET NOEXEC OFF
GO
