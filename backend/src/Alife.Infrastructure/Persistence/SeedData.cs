using Alife.Domain.Entities;
using Alife.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Alife.Infrastructure.Persistence;

public static class SeedData
{
	public static async Task EnsureSeededAsync(AlifeDbContext dbContext, CancellationToken cancellationToken = default)
	{
		if (await dbContext.Groups.AnyAsync(cancellationToken))
		{
			return;
		}

		var now = DateTime.UtcNow;
		
		// Group IDs
		var churchId = Guid.Parse("11111111-1111-1111-1111-111111111111");
		var youthId = Guid.Parse("33333333-3333-3333-3333-333333333333");
		var worshipId = Guid.Parse("44444444-4444-4444-4444-444444444444");
		var prayerId = Guid.Parse("77777777-7777-7777-7777-777777777777");
		var kidsId = Guid.Parse("88888888-8888-8888-8888-888888888888");
		var youngAdultsId = Guid.Parse("99999999-9999-9999-9999-999999999999");
		var smallGroupCentralId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
		var smallGroupWestId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
		var womensFellowshipId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");

		// Member IDs
		var adminId = Guid.Parse("22222222-2222-2222-2222-222222222222");
		var youthLeaderId = Guid.Parse("55555555-5555-5555-5555-555555555555");
		var youthCoLeaderId = Guid.Parse("66666666-6666-6666-6666-666666666666");
		var worshipLeaderId = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");
		var prayerLeaderId = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee");
		var kidsLeaderId = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff");
		var member1Id = Guid.Parse("10000000-0000-0000-0000-000000000001");
		var member2Id = Guid.Parse("10000000-0000-0000-0000-000000000002");
		var member3Id = Guid.Parse("10000000-0000-0000-0000-000000000003");
		var member4Id = Guid.Parse("10000000-0000-0000-0000-000000000004");
		var member5Id = Guid.Parse("10000000-0000-0000-0000-000000000005");
		var member6Id = Guid.Parse("10000000-0000-0000-0000-000000000006");
		var member7Id = Guid.Parse("10000000-0000-0000-0000-000000000007");

		// === GROUPS ===
		await dbContext.Groups.AddRangeAsync(
			new Group
			{
				Id = churchId,
				Name = "Alife Church",
				AccessType = AccessType.Protected,
				IsChurch = true,
				IsClosed = false,
				CreatedUtc = now,
				UpdatedUtc = now
			},
			new Group
			{
				Id = youthId,
				Name = "Youth Group (13-18)",
				ParentGroupId = churchId,
				AccessType = AccessType.Protected,
				IsChurch = false,
				IsClosed = false,
				CreatedUtc = now,
				UpdatedUtc = now
			},
			new Group
			{
				Id = worshipId,
				Name = "Worship Team",
				ParentGroupId = churchId,
				AccessType = AccessType.Private,
				IsChurch = false,
				IsClosed = false,
				CreatedUtc = now,
				UpdatedUtc = now
			},
			new Group
			{
				Id = prayerId,
				Name = "Prayer Ministry",
				ParentGroupId = churchId,
				AccessType = AccessType.Public,
				IsChurch = false,
				IsClosed = false,
				CreatedUtc = now,
				UpdatedUtc = now
			},
			new Group
			{
				Id = kidsId,
				Name = "Kids Ministry (5-12)",
				ParentGroupId = churchId,
				AccessType = AccessType.Protected,
				IsChurch = false,
				IsClosed = false,
				CreatedUtc = now,
				UpdatedUtc = now
			},
			new Group
			{
				Id = youngAdultsId,
				Name = "Young Adults (19-30)",
				ParentGroupId = churchId,
				AccessType = AccessType.Public,
				IsChurch = false,
				IsClosed = false,
				CreatedUtc = now,
				UpdatedUtc = now
			},
			new Group
			{
				Id = smallGroupCentralId,
				Name = "Small Group - Central District",
				ParentGroupId = churchId,
				AccessType = AccessType.Protected,
				IsChurch = false,
				IsClosed = false,
				CreatedUtc = now,
				UpdatedUtc = now
			},
			new Group
			{
				Id = smallGroupWestId,
				Name = "Small Group - West Side",
				ParentGroupId = churchId,
				AccessType = AccessType.Protected,
				IsChurch = false,
				IsClosed = false,
				CreatedUtc = now,
				UpdatedUtc = now
			},
			new Group
			{
				Id = womensFellowshipId,
				Name = "Women's Fellowship",
				ParentGroupId = churchId,
				AccessType = AccessType.Public,
				IsChurch = false,
				IsClosed = false,
				CreatedUtc = now,
				UpdatedUtc = now
			});

		// === MEMBERS ===
		await dbContext.Members.AddRangeAsync(
			new Member
			{
				Id = adminId,
				DisplayName = "Pastor John Smith",
				Sex = "Male",
				Age = 45,
				Email = "pastor@alife.church",
				PhoneE164 = "+10000000001",
				PhoneVerifiedUtc = now,
				IsRegistered = true,
				IsAdmin = true,
				CreatedUtc = now
			},
			new Member
			{
				Id = youthLeaderId,
				DisplayName = "Sarah Chen",
				Sex = "Female",
				Age = 28,
				Email = "sarah.chen@alife.church",
				PhoneE164 = "+10000000002",
				PhoneVerifiedUtc = now,
				IsRegistered = true,
				IsAdmin = false,
				CreatedUtc = now
			},
			new Member
			{
				Id = youthCoLeaderId,
				DisplayName = "Michael Rodriguez",
				Sex = "Male",
				Age = 26,
				Email = "michael.r@alife.church",
				PhoneE164 = "+10000000003",
				PhoneVerifiedUtc = now,
				IsRegistered = true,
				IsAdmin = false,
				CreatedUtc = now
			},
			new Member
			{
				Id = worshipLeaderId,
				DisplayName = "David Kim",
				Sex = "Male",
				Age = 32,
				Email = "david.kim@alife.church",
				PhoneE164 = "+10000000004",
				PhoneVerifiedUtc = now,
				IsRegistered = true,
				IsAdmin = false,
				CreatedUtc = now
			},
			new Member
			{
				Id = prayerLeaderId,
				DisplayName = "Mary Johnson",
				Sex = "Female",
				Age = 58,
				Email = "mary.j@alife.church",
				PhoneE164 = "+10000000005",
				PhoneVerifiedUtc = now,
				IsRegistered = true,
				IsAdmin = false,
				CreatedUtc = now
			},
			new Member
			{
				Id = kidsLeaderId,
				DisplayName = "Emily Thompson",
				Sex = "Female",
				Age = 35,
				Email = "emily.t@alife.church",
				PhoneE164 = "+10000000006",
				PhoneVerifiedUtc = now,
				IsRegistered = true,
				IsAdmin = false,
				CreatedUtc = now
			},
			new Member
			{
				Id = member1Id,
				DisplayName = "James Wilson",
				Sex = "Male",
				Age = 42,
				Email = "james.w@example.com",
				PhoneE164 = "+10000000011",
				PhoneVerifiedUtc = now,
				IsRegistered = true,
				IsAdmin = false,
				CreatedUtc = now
			},
			new Member
			{
				Id = member2Id,
				DisplayName = "Linda Garcia",
				Sex = "Female",
				Age = 39,
				Email = "linda.g@example.com",
				PhoneE164 = "+10000000012",
				PhoneVerifiedUtc = now,
				IsRegistered = true,
				IsAdmin = false,
				CreatedUtc = now
			},
			new Member
			{
				Id = member3Id,
				DisplayName = "Robert Lee",
				Sex = "Male",
				Age = 65,
				Email = "robert.l@example.com",
				PhoneE164 = "+10000000013",
				PhoneVerifiedUtc = now,
				IsRegistered = true,
				IsAdmin = false,
				CreatedUtc = now
			},
			new Member
			{
				Id = member4Id,
				DisplayName = "Jennifer Martinez",
				Sex = "Female",
				Age = 29,
				Email = "jennifer.m@example.com",
				PhoneE164 = "+10000000014",
				PhoneVerifiedUtc = now,
				IsRegistered = true,
				IsAdmin = false,
				CreatedUtc = now
			},
			new Member
			{
				Id = member5Id,
				DisplayName = "Daniel Brown",
				Sex = "Male",
				Age = 24,
				Email = "daniel.b@example.com",
				PhoneE164 = "+10000000015",
				PhoneVerifiedUtc = now,
				IsRegistered = true,
				IsAdmin = false,
				CreatedUtc = now
			},
			new Member
			{
				Id = member6Id,
				DisplayName = "Sophie Anderson",
				Sex = "Female",
				Age = 16,
				Email = "sophie.a@example.com",
				PhoneE164 = "+10000000016",
				PhoneVerifiedUtc = now,
				IsRegistered = true,
				IsAdmin = false,
				CreatedUtc = now
			},
			new Member
			{
				Id = member7Id,
				DisplayName = "Grace Wang",
				Sex = "Female",
				Age = 51,
				Email = "grace.w@example.com",
				PhoneE164 = "+10000000017",
				PhoneVerifiedUtc = now,
				IsRegistered = true,
				IsAdmin = false,
				CreatedUtc = now
			});

		// === MEMBERSHIPS ===
		await dbContext.GroupMemberships.AddRangeAsync(
			// Church memberships (Pastor is leader, others are members)
			new GroupMembership { Id = Guid.NewGuid(), GroupId = churchId, MemberId = adminId, Status = MembershipStatus.Approved, Role = MembershipRole.Leader, CreatedUtc = now, UpdatedUtc = now },
			new GroupMembership { Id = Guid.NewGuid(), GroupId = churchId, MemberId = youthLeaderId, Status = MembershipStatus.Approved, Role = MembershipRole.Member, CreatedUtc = now, UpdatedUtc = now },
			new GroupMembership { Id = Guid.NewGuid(), GroupId = churchId, MemberId = youthCoLeaderId, Status = MembershipStatus.Approved, Role = MembershipRole.Member, CreatedUtc = now, UpdatedUtc = now },
			new GroupMembership { Id = Guid.NewGuid(), GroupId = churchId, MemberId = worshipLeaderId, Status = MembershipStatus.Approved, Role = MembershipRole.Member, CreatedUtc = now, UpdatedUtc = now },
			new GroupMembership { Id = Guid.NewGuid(), GroupId = churchId, MemberId = prayerLeaderId, Status = MembershipStatus.Approved, Role = MembershipRole.Member, CreatedUtc = now, UpdatedUtc = now },
			new GroupMembership { Id = Guid.NewGuid(), GroupId = churchId, MemberId = kidsLeaderId, Status = MembershipStatus.Approved, Role = MembershipRole.Member, CreatedUtc = now, UpdatedUtc = now },
			new GroupMembership { Id = Guid.NewGuid(), GroupId = churchId, MemberId = member1Id, Status = MembershipStatus.Approved, Role = MembershipRole.Member, CreatedUtc = now, UpdatedUtc = now },
			new GroupMembership { Id = Guid.NewGuid(), GroupId = churchId, MemberId = member2Id, Status = MembershipStatus.Approved, Role = MembershipRole.Member, CreatedUtc = now, UpdatedUtc = now },
			new GroupMembership { Id = Guid.NewGuid(), GroupId = churchId, MemberId = member3Id, Status = MembershipStatus.Approved, Role = MembershipRole.Member, CreatedUtc = now, UpdatedUtc = now },
			new GroupMembership { Id = Guid.NewGuid(), GroupId = churchId, MemberId = member4Id, Status = MembershipStatus.Approved, Role = MembershipRole.Member, CreatedUtc = now, UpdatedUtc = now },
			new GroupMembership { Id = Guid.NewGuid(), GroupId = churchId, MemberId = member5Id, Status = MembershipStatus.Approved, Role = MembershipRole.Member, CreatedUtc = now, UpdatedUtc = now },
			new GroupMembership { Id = Guid.NewGuid(), GroupId = churchId, MemberId = member6Id, Status = MembershipStatus.Approved, Role = MembershipRole.Member, CreatedUtc = now, UpdatedUtc = now },
			new GroupMembership { Id = Guid.NewGuid(), GroupId = churchId, MemberId = member7Id, Status = MembershipStatus.Approved, Role = MembershipRole.Member, CreatedUtc = now, UpdatedUtc = now },
			
			// Youth Group
			new GroupMembership { Id = Guid.NewGuid(), GroupId = youthId, MemberId = youthLeaderId, Status = MembershipStatus.Approved, Role = MembershipRole.Leader, CreatedUtc = now, UpdatedUtc = now },
			new GroupMembership { Id = Guid.NewGuid(), GroupId = youthId, MemberId = youthCoLeaderId, Status = MembershipStatus.Approved, Role = MembershipRole.CoLeader, CreatedUtc = now, UpdatedUtc = now },
			new GroupMembership { Id = Guid.NewGuid(), GroupId = youthId, MemberId = member6Id, Status = MembershipStatus.Approved, Role = MembershipRole.Member, CreatedUtc = now, UpdatedUtc = now },
			
			// Worship Team
			new GroupMembership { Id = Guid.NewGuid(), GroupId = worshipId, MemberId = worshipLeaderId, Status = MembershipStatus.Approved, Role = MembershipRole.Leader, CreatedUtc = now, UpdatedUtc = now },
			new GroupMembership { Id = Guid.NewGuid(), GroupId = worshipId, MemberId = youthCoLeaderId, Status = MembershipStatus.Approved, Role = MembershipRole.Member, CreatedUtc = now, UpdatedUtc = now },
			new GroupMembership { Id = Guid.NewGuid(), GroupId = worshipId, MemberId = member4Id, Status = MembershipStatus.Approved, Role = MembershipRole.Member, CreatedUtc = now, UpdatedUtc = now },
			
			// Prayer Ministry
			new GroupMembership { Id = Guid.NewGuid(), GroupId = prayerId, MemberId = prayerLeaderId, Status = MembershipStatus.Approved, Role = MembershipRole.Leader, CreatedUtc = now, UpdatedUtc = now },
			new GroupMembership { Id = Guid.NewGuid(), GroupId = prayerId, MemberId = member3Id, Status = MembershipStatus.Approved, Role = MembershipRole.CoLeader, CreatedUtc = now, UpdatedUtc = now },
			new GroupMembership { Id = Guid.NewGuid(), GroupId = prayerId, MemberId = member7Id, Status = MembershipStatus.Approved, Role = MembershipRole.Member, CreatedUtc = now, UpdatedUtc = now },
			
			// Kids Ministry
			new GroupMembership { Id = Guid.NewGuid(), GroupId = kidsId, MemberId = kidsLeaderId, Status = MembershipStatus.Approved, Role = MembershipRole.Leader, CreatedUtc = now, UpdatedUtc = now },
			new GroupMembership { Id = Guid.NewGuid(), GroupId = kidsId, MemberId = member2Id, Status = MembershipStatus.Approved, Role = MembershipRole.CoLeader, CreatedUtc = now, UpdatedUtc = now },
			
			// Young Adults
			new GroupMembership { Id = Guid.NewGuid(), GroupId = youngAdultsId, MemberId = youthLeaderId, Status = MembershipStatus.Approved, Role = MembershipRole.Leader, CreatedUtc = now, UpdatedUtc = now },
			new GroupMembership { Id = Guid.NewGuid(), GroupId = youngAdultsId, MemberId = member5Id, Status = MembershipStatus.Approved, Role = MembershipRole.Member, CreatedUtc = now, UpdatedUtc = now },
			new GroupMembership { Id = Guid.NewGuid(), GroupId = youngAdultsId, MemberId = member4Id, Status = MembershipStatus.Approved, Role = MembershipRole.Member, CreatedUtc = now, UpdatedUtc = now },
			
			// Small Group Central
			new GroupMembership { Id = Guid.NewGuid(), GroupId = smallGroupCentralId, MemberId = member1Id, Status = MembershipStatus.Approved, Role = MembershipRole.Leader, CreatedUtc = now, UpdatedUtc = now },
			new GroupMembership { Id = Guid.NewGuid(), GroupId = smallGroupCentralId, MemberId = member2Id, Status = MembershipStatus.Approved, Role = MembershipRole.Member, CreatedUtc = now, UpdatedUtc = now },
			new GroupMembership { Id = Guid.NewGuid(), GroupId = smallGroupCentralId, MemberId = worshipLeaderId, Status = MembershipStatus.Approved, Role = MembershipRole.Member, CreatedUtc = now, UpdatedUtc = now },
			
			// Small Group West
			new GroupMembership { Id = Guid.NewGuid(), GroupId = smallGroupWestId, MemberId = member3Id, Status = MembershipStatus.Approved, Role = MembershipRole.Leader, CreatedUtc = now, UpdatedUtc = now },
			new GroupMembership { Id = Guid.NewGuid(), GroupId = smallGroupWestId, MemberId = member7Id, Status = MembershipStatus.Approved, Role = MembershipRole.Member, CreatedUtc = now, UpdatedUtc = now },
			
			// Women's Fellowship
			new GroupMembership { Id = Guid.NewGuid(), GroupId = womensFellowshipId, MemberId = member7Id, Status = MembershipStatus.Approved, Role = MembershipRole.Leader, CreatedUtc = now, UpdatedUtc = now },
			new GroupMembership { Id = Guid.NewGuid(), GroupId = womensFellowshipId, MemberId = prayerLeaderId, Status = MembershipStatus.Approved, Role = MembershipRole.CoLeader, CreatedUtc = now, UpdatedUtc = now },
			new GroupMembership { Id = Guid.NewGuid(), GroupId = womensFellowshipId, MemberId = member2Id, Status = MembershipStatus.Approved, Role = MembershipRole.Member, CreatedUtc = now, UpdatedUtc = now },
			new GroupMembership { Id = Guid.NewGuid(), GroupId = womensFellowshipId, MemberId = member4Id, Status = MembershipStatus.Approved, Role = MembershipRole.Member, CreatedUtc = now, UpdatedUtc = now },
			new GroupMembership { Id = Guid.NewGuid(), GroupId = womensFellowshipId, MemberId = member6Id, Status = MembershipStatus.Approved, Role = MembershipRole.Member, CreatedUtc = now, UpdatedUtc = now });

		// === PAGES ===
		var homePageId = Guid.NewGuid();
		var aboutPageId = Guid.NewGuid();
		var eventsPageId = Guid.NewGuid();
		var sermonsPageId = Guid.NewGuid();
		var contactPageId = Guid.NewGuid();
		var beliefsPageId = Guid.NewGuid();
		
		var youthUpdatesPageId = Guid.NewGuid();
		var youthActivitiesPageId = Guid.NewGuid();
		
		var worshipSongsPageId = Guid.NewGuid();
		var worshipSchedulePageId = Guid.NewGuid();
		
		var prayerRequestsPageId = Guid.NewGuid();
		var kidsResourcesPageId = Guid.NewGuid();
		var youngAdultsEventsPageId = Guid.NewGuid();

		await dbContext.Pages.AddRangeAsync(
			// === GLOBAL PAGES (English) ===
			new Page
			{
				Id = homePageId,
				Scope = PageScope.Global,
				CreatedByMemberId = adminId,
				Title = "Home",
				Description = "Welcome to Alife Church - A community of faith, hope, and love",
				TagsJson = "[\"home\",\"welcome\"]",
				Slug = "home",
				Language = "en",
				TitleDisplayStyle = "Default",
				Visibility = PageVisibility.VisiblePublic,
				UpdatedUtc = now
			},
			new Page
			{
				Id = aboutPageId,
				Scope = PageScope.Global,
				CreatedByMemberId = adminId,
				Title = "About Us",
				Description = "Learn about our church history, mission, and vision",
				TagsJson = "[\"about\",\"mission\"]",
				Slug = "about",
				Language = "en",
				TitleDisplayStyle = "Default",
				Visibility = PageVisibility.VisiblePublic,
				UpdatedUtc = now
			},
			new Page
			{
				Id = eventsPageId,
				Scope = PageScope.Global,
				CreatedByMemberId = adminId,
				Title = "Events Calendar",
				Description = "Upcoming church events and activities",
				TagsJson = "[\"events\",\"calendar\"]",
				Slug = "events",
				Language = "en",
				TitleDisplayStyle = "Default",
				Visibility = PageVisibility.VisiblePublic,
				UpdatedUtc = now
			},
			new Page
			{
				Id = sermonsPageId,
				Scope = PageScope.Global,
				CreatedByMemberId = adminId,
				Title = "Sermons",
				Description = "Watch and listen to our latest messages",
				TagsJson = "[\"sermons\",\"messages\"]",
				Slug = "sermons",
				Language = "en",
				TitleDisplayStyle = "Default",
				Visibility = PageVisibility.VisiblePublic,
				UpdatedUtc = now
			},
			new Page
			{
				Id = contactPageId,
				Scope = PageScope.Global,
				CreatedByMemberId = adminId,
				Title = "Contact Us",
				Description = "Get in touch with our church",
				TagsJson = "[\"contact\"]",
				Slug = "contact",
				Language = "en",
				TitleDisplayStyle = "Default",
				Visibility = PageVisibility.VisiblePublic,
				UpdatedUtc = now
			},
			new Page
			{
				Id = beliefsPageId,
				Scope = PageScope.Global,
				CreatedByMemberId = adminId,
				Title = "Our Beliefs",
				Description = "What we believe and teach",
				TagsJson = "[\"beliefs\",\"doctrine\"]",
				Slug = "beliefs",
				Language = "en",
				TitleDisplayStyle = "Default",
				Visibility = PageVisibility.VisiblePublic,
				UpdatedUtc = now
			},
			
			// === GLOBAL PAGES (Chinese) ===
			new Page
			{
				Id = Guid.NewGuid(),
				Scope = PageScope.Global,
				CreatedByMemberId = adminId,
				Title = "主页",
				Description = "欢迎来到 Alife 教会 - 一个充满信仰、希望和爱的社区",
				TagsJson = "[\"home\",\"welcome\"]",
				Slug = "home",
				Language = "zh",
				TitleDisplayStyle = "Default",
				Visibility = PageVisibility.VisiblePublic,
				UpdatedUtc = now
			},
			new Page
			{
				Id = Guid.NewGuid(),
				Scope = PageScope.Global,
				CreatedByMemberId = adminId,
				Title = "关于我们",
				Description = "了解我们的教会历史、使命和愿景",
				TagsJson = "[\"about\",\"mission\"]",
				Slug = "about",
				Language = "zh",
				TitleDisplayStyle = "Default",
				Visibility = PageVisibility.VisiblePublic,
				UpdatedUtc = now
			},
			new Page
			{
				Id = Guid.NewGuid(),
				Scope = PageScope.Global,
				CreatedByMemberId = adminId,
				Title = "活动日历",
				Description = "即将举行的教会活动",
				TagsJson = "[\"events\",\"calendar\"]",
				Slug = "events",
				Language = "zh",
				TitleDisplayStyle = "Default",
				Visibility = PageVisibility.VisiblePublic,
				UpdatedUtc = now
			},
			
			// === GROUP PAGES - Youth ===
			new Page
			{
				Id = youthUpdatesPageId,
				Scope = PageScope.Group,
				OwnerGroupId = youthId,
				CreatedByMemberId = youthLeaderId,
				Title = "Youth Updates",
				Description = "Latest news and announcements for youth group",
				TagsJson = "[\"youth\",\"updates\"]",
				Slug = "youth-updates",
				Language = "en",
				TitleDisplayStyle = "Default",
				Visibility = PageVisibility.VisibleToGroup,
				UpdatedUtc = now
			},
			new Page
			{
				Id = youthActivitiesPageId,
				Scope = PageScope.Group,
				OwnerGroupId = youthId,
				CreatedByMemberId = youthLeaderId,
				Title = "Youth Activities & Games",
				Description = "Fun activities we do together",
				TagsJson = "[\"youth\",\"activities\",\"games\"]",
				Slug = "youth-activities",
				Language = "en",
				TitleDisplayStyle = "Default",
				Visibility = PageVisibility.VisibleToGroup,
				UpdatedUtc = now
			},
			
			// === GROUP PAGES - Worship ===
			new Page
			{
				Id = worshipSongsPageId,
				Scope = PageScope.Group,
				OwnerGroupId = worshipId,
				CreatedByMemberId = worshipLeaderId,
				Title = "Song List",
				Description = "Current worship song rotation",
				TagsJson = "[\"worship\",\"songs\"]",
				Slug = "worship-songs",
				Language = "en",
				TitleDisplayStyle = "Default",
				Visibility = PageVisibility.VisibleToGroup,
				UpdatedUtc = now
			},
			new Page
			{
				Id = worshipSchedulePageId,
				Scope = PageScope.Group,
				OwnerGroupId = worshipId,
				CreatedByMemberId = worshipLeaderId,
				Title = "Practice Schedule",
				Description = "Weekly worship team practice times",
				TagsJson = "[\"worship\",\"schedule\"]",
				Slug = "worship-schedule",
				Language = "en",
				TitleDisplayStyle = "Default",
				Visibility = PageVisibility.VisibleToGroup,
				UpdatedUtc = now
			},
			
			// === GROUP PAGES - Prayer ===
			new Page
			{
				Id = prayerRequestsPageId,
				Scope = PageScope.Group,
				OwnerGroupId = prayerId,
				CreatedByMemberId = prayerLeaderId,
				Title = "Prayer Requests",
				Description = "Share your prayer needs with the community",
				TagsJson = "[\"prayer\",\"requests\"]",
				Slug = "prayer-requests",
				Language = "en",
				TitleDisplayStyle = "Default",
				Visibility = PageVisibility.VisibleToGroup,
				UpdatedUtc = now
			},
			
			// === GROUP PAGES - Kids Ministry ===
			new Page
			{
				Id = kidsResourcesPageId,
				Scope = PageScope.Group,
				OwnerGroupId = kidsId,
				CreatedByMemberId = kidsLeaderId,
				Title = "Kids Resources",
				Description = "Lessons, crafts, and activities for kids",
				TagsJson = "[\"kids\",\"resources\"]",
				Slug = "kids-resources",
				Language = "en",
				TitleDisplayStyle = "Default",
				Visibility = PageVisibility.VisibleToGroup,
				UpdatedUtc = now
			},
			
			// === GROUP PAGES - Young Adults ===
			new Page
			{
				Id = youngAdultsEventsPageId,
				Scope = PageScope.Group,
				OwnerGroupId = youngAdultsId,
				CreatedByMemberId = youthLeaderId,
				Title = "Young Adults Events",
				Description = "Gatherings, socials, and service opportunities",
				TagsJson = "[\"young-adults\",\"events\"]",
				Slug = "young-adults-events",
				Language = "en",
				TitleDisplayStyle = "Default",
				Visibility = PageVisibility.VisibleToGroup,
				UpdatedUtc = now
			});

		// === SECTIONS ===
		await dbContext.Sections.AddRangeAsync(
			// Home Page Sections
			new Section
			{
				Id = Guid.NewGuid(),
				PageId = homePageId,
				Order = 1,
				Type = SectionType.Hero,
				ContentJson = "{\"title\":\"Welcome to Alife Church\",\"subtitle\":\"Join us in worship every Sunday at 10:00 AM\",\"backgroundImage\":\"/images/church-hero.jpg\"}",
				StyleJson = "{\"height\":\"500px\"}"
			},
			new Section
			{
				Id = Guid.NewGuid(),
				PageId = homePageId,
				Order = 2,
				Type = SectionType.RichText,
				ContentJson = "{\"html\":\"<h2>We are a community of believers</h2><p>At Alife Church, we come together to worship God, grow in faith, and serve our community. Whether you're new to church or have been following Jesus for years, you'll find a home here.</p>\"}",
				StyleJson = "{}"
			},
			
			// About Page Sections
			new Section
			{
				Id = Guid.NewGuid(),
				PageId = aboutPageId,
				Order = 1,
				Type = SectionType.RichText,
				ContentJson = "{\"html\":\"<h1>About Alife Church</h1><p>Founded in 2010, Alife Church has been serving our community for over a decade. Our mission is to know Christ and make Him known through worship, discipleship, and service.</p><h2>Our Vision</h2><p>To be a Christ-centered community where people of all backgrounds can encounter God, grow in faith, and discover their purpose.</p><h2>Our Values</h2><ul><li>Biblical Teaching</li><li>Authentic Worship</li><li>Community & Connection</li><li>Serving Others</li><li>Global Mission</li></ul>\"}",
				StyleJson = "{}"
			},
			
			// Events Page
			new Section
			{
				Id = Guid.NewGuid(),
				PageId = eventsPageId,
				Order = 1,
				Type = SectionType.RichText,
				ContentJson = "{\"html\":\"<h2>Upcoming Events</h2><ul><li><strong>March 15:</strong> Sunday Service - Join us for worship at 10:00 AM</li><li><strong>March 18:</strong> Prayer Meeting - Wednesday evening prayer at 7:00 PM</li><li><strong>March 22:</strong> Youth Game Night - Fun games and pizza for teens</li></ul>\"}",
				StyleJson = "{}"
			},
			
			// Sermons Page
			new Section
			{
				Id = Guid.NewGuid(),
				PageId = sermonsPageId,
				Order = 1,
				Type = SectionType.SermonList,
				ContentJson = "{\"title\":\"Recent Messages\"}",
				StyleJson = "{}"
			},
			
			// Contact Page
			new Section
			{
				Id = Guid.NewGuid(),
				PageId = contactPageId,
				Order = 1,
				Type = SectionType.RichText,
				ContentJson = "{\"html\":\"<h1>Get in Touch</h1><p><strong>Address:</strong> 123 Church Street, City, State 12345</p><p><strong>Phone:</strong> (555) 123-4567</p><p><strong>Email:</strong> info@alife.church</p><h2>Service Times</h2><p>Sunday Worship: 10:00 AM<br>Wednesday Prayer: 7:00 PM</p>\"}",
				StyleJson = "{}"
			},
			
			// Beliefs Page
			new Section
			{
				Id = Guid.NewGuid(),
				PageId = beliefsPageId,
				Order = 1,
				Type = SectionType.RichText,
				ContentJson = "{\"html\":\"<h1>What We Believe</h1><h2>The Bible</h2><p>We believe the Bible is the inspired and authoritative Word of God.</p><h2>God</h2><p>We believe in one God, eternally existing in three persons: Father, Son, and Holy Spirit.</p><h2>Jesus Christ</h2><p>We believe Jesus Christ is the Son of God, who died for our sins and rose again.</p><h2>Salvation</h2><p>We believe salvation is a gift of God's grace through faith in Jesus Christ.</p><h2>The Church</h2><p>We believe the church is the body of Christ, called to worship, fellowship, and service.</p>\"}",
				StyleJson = "{}"
			},
			
			// Youth Updates Page
			new Section
			{
				Id = Guid.NewGuid(),
				PageId = youthUpdatesPageId,
				Order = 1,
				Type = SectionType.RichText,
				ContentJson = "{\"html\":\"<h2>Youth Group News</h2><h3>Spring Retreat Registration Open!</h3><p>Sign up by March 20th for our weekend retreat. Cost: $75</p><h3>New Bible Study Series</h3><p>Starting this Friday - Book of James</p>\"}",
				StyleJson = "{}"
			},
			
			// Youth Activities Page
			new Section
			{
				Id = Guid.NewGuid(),
				PageId = youthActivitiesPageId,
				Order = 1,
				Type = SectionType.RichText,
				ContentJson = "{\"html\":\"<h2>Regular Activities</h2><ul><li>Friday Night Hangout (7-9 PM)</li><li>Sunday Small Groups (after service)</li><li>Monthly Game Nights</li><li>Summer Mission Trip</li></ul><p>We love having fun together while growing in faith!</p>\"}",
				StyleJson = "{}"
			},
			
			// Worship Songs Page
			new Section
			{
				Id = Guid.NewGuid(),
				PageId = worshipSongsPageId,
				Order = 1,
				Type = SectionType.RichText,
				ContentJson = "{\"html\":\"<h2>This Month's Set List</h2><ol><li>Way Maker - Sinach</li><li>Goodness of God - Bethel Music</li><li>Build My Life - Pat Barrett</li><li>Oceans - Hillsong United</li><li>10,000 Reasons - Matt Redman</li></ol><p>Practice tracks available on our shared drive.</p>\"}",
				StyleJson = "{}"
			},
			
			// Worship Schedule Page
			new Section
			{
				Id = Guid.NewGuid(),
				PageId = worshipSchedulePageId,
				Order = 1,
				Type = SectionType.RichText,
				ContentJson = "{\"html\":\"<h2>Practice Schedule</h2><ul><li><strong>March 12 - Thursday Practice:</strong> 7:00 PM - 9:00 PM in sanctuary</li><li><strong>March 14 - Saturday Run-through:</strong> 9:00 AM - sound check and full run</li></ul>\"}",
				StyleJson = "{}"
			},
			
			// Prayer Requests Page
			new Section
			{
				Id = Guid.NewGuid(),
				PageId = prayerRequestsPageId,
				Order = 1,
				Type = SectionType.RichText,
				ContentJson = "{\"html\":\"<h2>Current Prayer Requests</h2><p><em>Please keep these needs in your prayers:</em></p><ul><li>Health and healing for Robert's surgery recovery</li><li>Wisdom for church leadership decisions</li><li>Mission trip to Honduras in April</li><li>Youth preparing for college transitions</li></ul><p>To submit a prayer request, contact Mary Johnson.</p>\"}",
				StyleJson = "{}"
			},
			
			// Kids Resources Page
			new Section
			{
				Id = Guid.NewGuid(),
				PageId = kidsResourcesPageId,
				Order = 1,
				Type = SectionType.RichText,
				ContentJson = "{\"html\":\"<h2>This Month's Theme: God's Creation</h2><p><strong>Memory Verse:</strong> 'In the beginning God created the heavens and the earth.' - Genesis 1:1</p><h3>Activities</h3><ul><li>Creation coloring pages</li><li>Nature scavenger hunt</li><li>Animal matching game</li></ul><p>Craft supplies available in the kids room!</p>\"}",
				StyleJson = "{}"
			},
			
			// Young Adults Events Page
			new Section
			{
				Id = Guid.NewGuid(),
				PageId = youngAdultsEventsPageId,
				Order = 1,
				Type = SectionType.RichText,
				ContentJson = "{\"html\":\"<h2>Upcoming Events</h2><ul><li><strong>March 16 - Coffee & Community:</strong> Saturday 10 AM at Downtown Cafe</li><li><strong>March 23 - Serve Day:</strong> Volunteering at local food bank</li><li><strong>April 5 - Hike & Worship:</strong> Outdoor worship at Summit Trail</li></ul>\"}",
				StyleJson = "{}"
			});

		await dbContext.SaveChangesAsync(cancellationToken);
	}
}