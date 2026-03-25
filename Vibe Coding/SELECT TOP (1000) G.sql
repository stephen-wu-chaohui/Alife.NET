SELECT TOP (1000) G.Name
      ,GM.GroupId
      ,U.DisplayName
      ,U.Email
      ,U.PhoneE164
      ,GM.MemberId
      ,GM.Status
      ,GM.Role
  FROM [AlifeDb].[dbo].[GroupMemberships] GM
    INNER JOIN [AlifeDb].[dbo].[Groups] G ON GM.GroupId = G.Id
    INNER JOIN [AlifeDb].[dbo].[Members] U ON GM.MemberId = U.Id
    WHERE G.Name = 'Alife'

TRUNCATE TABLE [AlifeDb].[dbo].[Members]
INSERT INTO [AlifeDb].[dbo].[Members] (DisplayName, Email, PhoneE164)
VALUES ('Stephen', 'stephen.wu.chohui@gmail.com', '+642102591292');

SELECT * FROM Members

DELETE FROM [AlifeDb].[dbo].[Groups]
WHERE ParentGroupId IS NOT NULL

TRUNCATE TABLE [AlifeDb].[dbo].[GroupMemberships]

INSERT INTO [AlifeDb].[dbo].[GroupMemberships] (Id, GroupId, MemberId, Status, Role)
VALUES (1, 1, 1, 'Active', 'Owner');

DECLARE @StephenID UNIQUEIDENTIFIER = (SELECT Id FROM [AlifeDb].[dbo].[Members] WHERE PhoneE164='+642102591292');
DECLARE @ChurchGroupID UNIQUEIDENTIFIER = (SELECT Id FROM [AlifeDb].[dbo].[Groups] WHERE Name='Alife Church');
INSERT INTO [AlifeDb].[dbo].[GroupMemberships] (Id, GroupId, MemberId, Status, Role, CreatedUtc, UpdatedUtc)
VALUES (NEWID(), @ChurchGroupID, @StephenID, 1, 2, GETUTCDATE(), GETUTCDATE());

SELECT * FROM Members
SELECT * FROM GroupMemberships
SELECT * FROM Groups
SELECT * FROM Pages
SELECT * FROM Sections

SELECT * FROM [AlifeDb].[dbo].[Members] 
WHERE PhoneE164='+642102591292'

SELECT * FROM [AlifeDb].[dbo].[Groups] 

SELECT * FROM [AlifeDb].[dbo].[GroupMemberships]

select * from [AlifeDb].[dbo].[Pages]

TRUNCATE TABLE [AlifeDb].[dbo].[GroupMemberships];

INSERT INTO [AlifeDb].[dbo].[GroupMemberships] (Id, GroupId, MemberId, Status, Role, CreatedUtc, UpdatedUtc)
SELECT NEWID(), Id, (SELECT Id FROM [AlifeDb].[dbo].[Members] WHERE PhoneE164='+642102591292'), 2, 2, GETUTCDATE(), GETUTCDATE()
FROM [AlifeDb].[dbo].[Groups]

