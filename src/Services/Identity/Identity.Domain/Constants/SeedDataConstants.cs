using Identity.Domain.Enums;

namespace Identity.Domain.Constants;


public static class SeedDataConstants
{
    
    public static class DefaultRoles
    {
        public const string Admin = "Admin";
        public const string Staff = "Staff";
        public const string Member = "Member";
        public static IEnumerable<string> All => new[] { Admin, Staff, Member };
    }

    public static class DefaultUsers
    {
        public static readonly UserSeedData Administrator = new(
            Email: "admin@stemify.com",
            Password: "Admin123!",
            Role: "Admin",
            IsSystem: true
        );

        public static readonly UserSeedData DefaultStaff = new(
            Email: "staff@stemify.com",
            Password: "Staff123!",
            Role: "Staff",
            IsSystem: true
        );

        public static IEnumerable<UserSeedData> All =>
            new[] { Administrator, DefaultStaff };
    }

    
    public static class DefaultUsersV2
    {
        public static readonly UserSeedDataV2 Administrator = new(
            Id: "0576cb54-72b7-487d-83de-74e3e78c1050",
            Email: "admin@stemify.com",
            Password: "Admin123!",
            Role: "Admin",
            IsSystem: true
        );

        public static readonly UserSeedDataV2 DefaultStaff = new(
            Id: "bf2a1b93-5417-4214-8aac-840ac13a64bd",
            Email: "staff@stemify.com",
            Password: "Staff123!",
            Role: "Staff",
            IsSystem: true
        );

        public static readonly UserSeedDataV2 DefaultMember1 = new(
            Id: "ab6ffd2c-bab9-4f4a-ad46-b34179655b35",
            Email: "member1@stemify.com",
            Password: "Member123!",
            Role: "Member",
            IsSystem: true
        );

        public static readonly UserSeedDataV2 DefaultMember2 = new(
            Id: "0874973b-6fe5-427f-83e1-703780aa0bd5",
            Email: "member2@stemify.com",
            Password: "Member123!",
            Role: "Member",
            IsSystem: true
        );

        public static readonly UserSeedDataV2 DefaultMember3 = new(
            Id: "c8d4e5f6-7a8b-9c0d-1e2f-3a4b5c6d7e8f",
            Email: "member3@stemify.com",
            Password: "Member123!",
            Role: "Member",
            IsSystem: true
        );

        public static readonly UserSeedDataV2 DefaultMember4 = new(
            Id: "d9e5f6a7-8b9c-0d1e-2f3a-4b5c6d7e8f9a",
            Email: "member4@stemify.com",
            Password: "Member123!",
            Role: "Member",
            IsSystem: true
        );

        public static readonly UserSeedDataV2 DefaultMember5 = new(
            Id: "e0f6a7b8-9c0d-1e2f-3a4b-5c6d7e8f9a0b",
            Email: "member5@stemify.com",
            Password: "Member123!",
            Role: "Member",
            IsSystem: true
        );

        public static readonly UserSeedDataV2 DefaultMember6 = new(
            Id: "f1a7b8c9-0d1e-2f3a-4b5c-6d7e8f9a0b1c",
            Email: "member6@stemify.com",
            Password: "Member123!",
            Role: "Member",
            IsSystem: true
        );

        public static readonly UserSeedDataV2 DefaultMember7 = new(
            Id: "a2b8c9d0-1e2f-3a4b-5c6d-7e8f9a0b1c2d",
            Email: "member7@stemify.com",
            Password: "Member123!",
            Role: "Member",
            IsSystem: true
        );

        public static readonly UserSeedDataV2 DefaultMember8 = new(
            Id: "b3c9d0e1-2f3a-4b5c-6d7e-8f9a0b1c2d3e",
            Email: "member8@stemify.com",
            Password: "Member123!",
            Role: "Member",
            IsSystem: true
        );

        public static readonly UserSeedDataV2 DefaultMember9 = new(
            Id: "c4d0e1f2-3a4b-5c6d-7e8f-9a0b1c2d3e4f",
            Email: "member9@stemify.com",
            Password: "Member123!",
            Role: "Member",
            IsSystem: true
        );

        public static readonly UserSeedDataV2 DefaultMember10 = new(
            Id: "d5e1f2a3-4b5c-6d7e-8f9a-0b1c2d3e4f5a",
            Email: "member10@stemify.com",
            Password: "Member123!",
            Role: "Member",
            IsSystem: true
        );

        // Additional Members with Vietnamese names and FPT email format
        public static readonly UserSeedDataV2 Member11 = new(
            Id: "e6f2a3b4-5c6d-7e8f-9a0b-1c2d3e4f5a6b",
            Email: "lanhn183493@fpt.edu.vn",
            Password: "Member123!",
            Role: "Member",
            IsSystem: true
        );

        public static readonly UserSeedDataV2 Member12 = new(
            Id: "f7a3b4c5-6d7e-8f9a-0b1c-2d3e4f5a6b7c",
            Email: "minhnt245678@fpt.edu.vn",
            Password: "Member123!",
            Role: "Member",
            IsSystem: true
        );

        public static readonly UserSeedDataV2 Member13 = new(
            Id: "a8b4c5d6-7e8f-9a0b-1c2d-3e4f5a6b7c8d",
            Email: "anhtv312456@fpt.edu.vn",
            Password: "Member123!",
            Role: "Member",
            IsSystem: true
        );

        public static readonly UserSeedDataV2 Member14 = new(
            Id: "b9c5d6e7-8f9a-0b1c-2d3e-4f5a6b7c8d9e",
            Email: "linhpt478901@fpt.edu.vn",
            Password: "Member123!",
            Role: "Member",
            IsSystem: true
        );

        public static readonly UserSeedDataV2 Member15 = new(
            Id: "c0d6e7f8-9a0b-1c2d-3e4f-5a6b7c8d9e0f",
            Email: "hoangnd523456@fpt.edu.vn",
            Password: "Member123!",
            Role: "Member",
            IsSystem: true
        );

        public static readonly UserSeedDataV2 Member16 = new(
            Id: "d1e7f8a9-0b1c-2d3e-4f5a-6b7c8d9e0f1a",
            Email: "thuylm634567@fpt.edu.vn",
            Password: "Member123!",
            Role: "Member",
            IsSystem: true
        );

        public static readonly UserSeedDataV2 Member17 = new(
            Id: "e2f8a9b0-1c2d-3e4f-5a6b-7c8d9e0f1a2b",
            Email: "duongnv745678@fpt.edu.vn",
            Password: "Member123!",
            Role: "Member",
            IsSystem: true
        );

        public static readonly UserSeedDataV2 Member18 = new(
            Id: "f3a9b0c1-2d3e-4f5a-6b7c-8d9e0f1a2b3c",
            Email: "khanhph856789@fpt.edu.vn",
            Password: "Member123!",
            Role: "Member",
            IsSystem: true
        );

        public static readonly UserSeedDataV2 Member19 = new(
            Id: "a4b0c1d2-3e4f-5a6b-7c8d-9e0f1a2b3c4d",
            Email: "quanglt967890@fpt.edu.vn",
            Password: "Member123!",
            Role: "Member",
            IsSystem: true
        );

        public static readonly UserSeedDataV2 Member20 = new(
            Id: "b5c1d2e3-4f5a-6b7c-8d9e-0f1a2b3c4d5e",
            Email: "haivd107891@fpt.edu.vn",
            Password: "Member123!",
            Role: "Member",
            IsSystem: true
        );

        public static readonly UserSeedDataV2 Member21 = new(
            Id: "c6d2e3f4-5a6b-7c8d-9e0f-1a2b3c4d5e6f",
            Email: "tramnt218902@fpt.edu.vn",
            Password: "Member123!",
            Role: "Member",
            IsSystem: true
        );

        public static readonly UserSeedDataV2 Member22 = new(
            Id: "d7e3f4a5-6b7c-8d9e-0f1a-2b3c4d5e6f7a",
            Email: "namdt329013@fpt.edu.vn",
            Password: "Member123!",
            Role: "Member",
            IsSystem: true
        );

        public static readonly UserSeedDataV2 Member23 = new(
            Id: "e8f4a5b6-7c8d-9e0f-1a2b-3c4d5e6f7a8b",
            Email: "mynt430124@fpt.edu.vn",
            Password: "Member123!",
            Role: "Member",
            IsSystem: true
        );

        public static readonly UserSeedDataV2 Member24 = new(
            Id: "f9a5b6c7-8d9e-0f1a-2b3c-4d5e6f7a8b9c",
            Email: "longbt541235@fpt.edu.vn",
            Password: "Member123!",
            Role: "Member",
            IsSystem: true
        );

        public static readonly UserSeedDataV2 Member25 = new(
            Id: "a0b6c7d8-9e0f-1a2b-3c4d-5e6f7a8b9c0d",
            Email: "ngocph652346@fpt.edu.vn",
            Password: "Member123!",
            Role: "Member",
            IsSystem: true
        );

        public static readonly UserSeedDataV2 Member26 = new(Id: "1a2b3c4d-5e6f-7a8b-9c0d-1e2f3a4b5c6d", Email: "annt123456@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member27 = new(Id: "2b3c4d5e-6f7a-8b9c-0d1e-2f3a4b5c6d7e", Email: "baotv234567@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member28 = new(Id: "3c4d5e6f-7a8b-9c0d-1e2f-3a4b5c6d7e8f", Email: "chilt345678@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member29 = new(Id: "4d5e6f7a-8b9c-0d1e-2f3a-4b5c6d7e8f9a", Email: "dungpd456789@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member30 = new(Id: "5e6f7a8b-9c0d-1e2f-3a4b-5c6d7e8f9a0b", Email: "emht567890@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member31 = new(Id: "6f7a8b9c-0d1e-2f3a-4b5c-6d7e8f9a0b1c", Email: "giangvt678901@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member32 = new(Id: "7a8b9c0d-1e2f-3a4b-5c6d-7e8f9a0b1c2d", Email: "hanhdt789012@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member33 = new(Id: "8b9c0d1e-2f3a-4b5c-6d7e-8f9a0b1c2d3e", Email: "hungbv890123@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member34 = new(Id: "9c0d1e2f-3a4b-5c6d-7e8f-9a0b1c2d3e4f", Email: "huongdt901234@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member35 = new(Id: "0d1e2f3a-4b5c-6d7e-8f9a-0b1c2d3e4f5a", Email: "khanhlv012345@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member36 = new(Id: "1e2f3a4b-5c6d-7e8f-9a0b-1c2d3e4f5a6b", Email: "lanhn123456@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member37 = new(Id: "2f3a4b5c-6d7e-8f9a-0b1c-2d3e4f5a6b7c", Email: "linhpt234567@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member38 = new(Id: "3a4b5c6d-7e8f-9a0b-1c2d-3e4f5a6b7c8d", Email: "maitt345678@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member39 = new(Id: "4b5c6d7e-8f9a-0b1c-2d3e-4f5a6b7c8d9e", Email: "namlv456789@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member40 = new(Id: "5c6d7e8f-9a0b-1c2d-3e4f-5a6b7c8d9e0f", Email: "ngaht567890@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member41 = new(Id: "6d7e8f9a-0b1c-2d3e-4f5a-6b7c8d9e0f1a", Email: "oanhvt678901@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member42 = new(Id: "7e8f9a0b-1c2d-3e4f-5a6b-7c8d9e0f1a2b", Email: "phongdv789012@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member43 = new(Id: "8f9a0b1c-2d3e-4f5a-6b7c-8d9e0f1a2b3c", Email: "quanbv890123@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member44 = new(Id: "9a0b1c2d-3e4f-5a6b-7c8d-9e0f1a2b3c4d", Email: "quynhdt901234@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member45 = new(Id: "a0b1c2d3-4e5f-6a7b-8c9d-0e1f2a3b4c5d", Email: "sonlv012345@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member46 = new(Id: "b1c2d3e4-5f6a-7b8c-9d0e-1f2a3b4c5d6e", Email: "tamnt123456@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member47 = new(Id: "c2d3e4f5-6a7b-8c9d-0e1f-2a3b4c5d6e7f", Email: "thaopt234567@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member48 = new(Id: "d3e4f5a6-7b8c-9d0e-1f2a-3b4c5d6e7f8a", Email: "thanhtv345678@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member49 = new(Id: "e4f5a6b7-8c9d-0e1f-2a3b-4c5d6e7f8a9b", Email: "thult456789@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member50 = new(Id: "f5a6b7c8-9d0e-1f2a-3b4c-5d6e7f8a9b0c", Email: "tranght567890@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member51 = new(Id: "a6b7c8d9-0e1f-2a3b-4c5d-6e7f8a9b0c1d", Email: "tuanvv678901@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member52 = new(Id: "b7c8d9e0-1f2a-3b4c-5d6e-7f8a9b0c1d2e", Email: "uyendt789012@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member53 = new(Id: "c8d9e0f1-2a3b-4c5d-6e7f-8a9b0c1d2e3f", Email: "vietbv890123@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member54 = new(Id: "d9e0f1a2-3b4c-5d6e-7f8a-9b0c1d2e3f4a", Email: "vydt901234@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member55 = new(Id: "e0f1a2b3-4c5d-6e7f-8a9b-0c1d2e3f4a5b", Email: "yenlt012345@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member56 = new(Id: "f1a2b3c4-5d6e-7f8a-9b0c-1d2e3f4a5b6c", Email: "anhnt123456@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member57 = new(Id: "a2b3c4d5-6e7f-8a9b-0c1d-2e3f4a5b6c7d", Email: "binhtv234567@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member58 = new(Id: "b3c4d5e6-7f8a-9b0c-1d2e-3f4a5b6c7d8e", Email: "cuonglv345678@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member59 = new(Id: "c4d5e6f7-8a9b-0c1d-2e3f-4a5b6c7d8e9f", Email: "duongpv456789@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member60 = new(Id: "d5e6f7a8-9b0c-1d2e-3f4a-5b6c7d8e9f0a", Email: "duchv567890@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member61 = new(Id: "e6f7a8b9-0c1d-2e3f-4a5b-6c7d8e9f0a1b", Email: "giavt678901@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member62 = new(Id: "f7a8b9c0-1d2e-3f4a-5b6c-7d8e9f0a1b2c", Email: "hadt789012@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member63 = new(Id: "a8b9c0d1-2e3f-4a5b-6c7d-8e9f0a1b2c3d", Email: "hieubv890123@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member64 = new(Id: "b9c0d1e2-3f4a-5b6c-7d8e-9f0a1b2c3d4e", Email: "hoadt901234@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member65 = new(Id: "c0d1e2f3-4a5b-6c7d-8e9f-0a1b2c3d4e5f", Email: "huylv012345@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member66 = new(Id: "d1e2f3a4-5b6c-7d8e-9f0a-1b2c3d4e5f6a", Email: "khoanv123456@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member67 = new(Id: "e2f3a4b5-6c7d-8e9f-0a1b-2c3d4e5f6a7b", Email: "kienpv234567@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member68 = new(Id: "f3a4b5c6-7d8e-9f0a-1b2c-3d4e5f6a7b8c", Email: "loantt345678@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member69 = new(Id: "a4b5c6d7-8e9f-0a1b-2c3d-4e5f6a7b8c9d", Email: "longlv456789@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member70 = new(Id: "b5c6d7e8-9f0a-1b2c-3d4e-5f6a7b8c9d0e", Email: "minhhv567890@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member71 = new(Id: "c6d7e8f9-0a1b-2c3d-4e5f-6a7b8c9d0e1f", Email: "nhungvt678901@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member72 = new(Id: "d7e8f9a0-1b2c-3d4e-5f6a-7b8c9d0e1f2a", Email: "phucdv789012@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member73 = new(Id: "e8f9a0b1-2c3d-4e5f-6a7b-8c9d0e1f2a3b", Email: "quangbv890123@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member74 = new(Id: "f9a0b1c2-3d4e-5f6a-7b8c-9d0e1f2a3b4c", Email: "quyendt901234@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member75 = new(Id: "a0b1c2d3-4e5f-6a7b-8c9d-0e1f2a3b4c5d", Email: "sanglv012345@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member76 = new(Id: "b1c2d3e4-5f6a-7b8c-9d0e-1f2a3b4c5d6e", Email: "tainv123456@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member77 = new(Id: "c2d3e4f5-6a7b-8c9d-0e1f-2a3b4c5d6e7f", Email: "thangpv234567@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member78 = new(Id: "d3e4f5a6-7b8c-9d0e-1f2a-3b4c5d6e7f8a", Email: "thitt345678@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member79 = new(Id: "e4f5a6b7-8c9d-0e1f-2a3b-4c5d6e7f8a9b", Email: "tienlv456789@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member80 = new(Id: "f5a6b7c8-9d0e-1f2a-3b4c-5d6e7f8a9b0c", Email: "trunghv567890@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member81 = new(Id: "a6b7c8d9-0e1f-2a3b-4c5d-6e7f8a9b0c1d", Email: "tuvv678901@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member82 = new(Id: "b7c8d9e0-1f2a-3b4c-5d6e-7f8a9b0c1d2e", Email: "vandt789012@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member83 = new(Id: "c8d9e0f1-2a3b-4c5d-6e7f-8a9b0c1d2e3f", Email: "vinhbv890123@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member84 = new(Id: "d9e0f1a2-3b4c-5d6e-7f8a-9b0c1d2e3f4a", Email: "xuandt901234@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member85 = new(Id: "e0f1a2b3-4c5d-6e7f-8a9b-0c1d2e3f4a5b", Email: "yenlt012345@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member86 = new(Id: "f1a2b3c4-5d6e-7f8a-9b0c-1d2e3f4a5b6c", Email: "anhnt123456@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member87 = new(Id: "a2b3c4d5-6e7f-8a9b-0c1d-2e3f4a5b6c7d", Email: "bichpt234567@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member88 = new(Id: "b3c4d5e6-7f8a-9b0c-1d2e-3f4a5b6c7d8e", Email: "camtt345678@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member89 = new(Id: "c4d5e6f7-8a9b-0c1d-2e3f-4a5b6c7d8e9f", Email: "dunglt456789@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member90 = new(Id: "d5e6f7a8-9b0c-1d2e-3f4a-5b6c7d8e9f0a", Email: "danht567890@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member91 = new(Id: "e6f7a8b9-0c1d-2e3f-4a5b-6c7d8e9f0a1b", Email: "havt678901@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member92 = new(Id: "f7a8b9c0-1d2e-3f4a-5b6c-7d8e9f0a1b2c", Email: "hangdt789012@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member93 = new(Id: "a8b9c0d1-2e3f-4a5b-6c7d-8e9f0a1b2c3d", Email: "hoabt890123@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member94 = new(Id: "b9c0d1e2-3f4a-5b6c-7d8e-9f0a1b2c3d4e", Email: "hongdt901234@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member95 = new(Id: "c0d1e2f3-4a5b-6c7d-8e9f-0a1b2c3d4e5f", Email: "huelt012345@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member96 = new(Id: "d1e2f3a4-5b6c-7d8e-9f0a-1b2c3d4e5f6a", Email: "khuent123456@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member97 = new(Id: "e2f3a4b5-6c7d-8e9f-0a1b-2c3d4e5f6a7b", Email: "lienpt234567@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member98 = new(Id: "f3a4b5c6-7d8e-9f0a-1b2c-3d4e5f6a7b8c", Email: "lytt345678@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member99 = new(Id: "a4b5c6d7-8e9f-0a1b-2c3d-4e5f6a7b8c9d", Email: "mailt456789@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member100 = new(Id: "b5c6d7e8-9f0a-1b2c-3d4e-5f6a7b8c9d0e", Email: "ngaht567890@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member101 = new(Id: "c6d7e8f9-0a1b-2c3d-4e5f-6a7b8c9d0e1f", Email: "nhivt678901@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member102 = new(Id: "d7e8f9a0-1b2c-3d4e-5f6a-7b8c9d0e1f2a", Email: "phuongdt789012@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member103 = new(Id: "e8f9a0b1-2c3d-4e5f-6a7b-8c9d0e1f2a3b", Email: "quebt890123@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member104 = new(Id: "f9a0b1c2-3d4e-5f6a-7b8c-9d0e1f2a3b4c", Email: "quyendt901234@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member105 = new(Id: "a0b1c2d3-4e5f-6a7b-8c9d-0e1f2a3b4c5d", Email: "suonglt012345@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member106 = new(Id: "b1c2d3e4-5f6a-7b8c-9d0e-1f2a3b4c5d6e", Email: "thanhnt123456@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member107 = new(Id: "c2d3e4f5-6a7b-8c9d-0e1f-2a3b4c5d6e7f", Email: "thaopt234567@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member108 = new(Id: "d3e4f5a6-7b8c-9d0e-1f2a-3b4c5d6e7f8a", Email: "thott345678@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member109 = new(Id: "e4f5a6b7-8c9d-0e1f-2a3b-4c5d6e7f8a9b", Email: "thuylt456789@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member110 = new(Id: "f5a6b7c8-9d0e-1f2a-3b4c-5d6e7f8a9b0c", Email: "trinhht567890@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member111 = new(Id: "a6b7c8d9-0e1f-2a3b-4c5d-6e7f8a9b0c1d", Email: "tuyetvt678901@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member112 = new(Id: "b7c8d9e0-1f2a-3b4c-5d6e-7f8a9b0c1d2e", Email: "uyendt789012@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member113 = new(Id: "c8d9e0f1-2a3b-4c5d-6e7f-8a9b0c1d2e3f", Email: "vanbt890123@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member114 = new(Id: "d9e0f1a2-3b4c-5d6e-7f8a-9b0c1d2e3f4a", Email: "vydt901234@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member115 = new(Id: "e0f1a2b3-4c5d-6e7f-8a9b-0c1d2e3f4a5b", Email: "yenlt012345@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member116 = new(Id: "f1a2b3c4-5d6e-7f8a-9b0c-1d2e3f4a5b6c", Email: "annt123456@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member117 = new(Id: "a2b3c4d5-6e7f-8a9b-0c1d-2e3f4a5b6c7d", Email: "baotv234567@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member118 = new(Id: "b3c4d5e6-7f8a-9b0c-1d2e-3f4a5b6c7d8e", Email: "chilt345678@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member119 = new(Id: "c4d5e6f7-8a9b-0c1d-2e3f-4a5b6c7d8e9f", Email: "dungpd456789@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member120 = new(Id: "d5e6f7a8-9b0c-1d2e-3f4a-5b6c7d8e9f0a", Email: "emht567890@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member121 = new(Id: "e6f7a8b9-0c1d-2e3f-4a5b-6c7d8e9f0a1b", Email: "giangvt678901@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member122 = new(Id: "f7a8b9c0-1d2e-3f4a-5b6c-7d8e9f0a1b2c", Email: "hanhdt789012@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member123 = new(Id: "a8b9c0d1-2e3f-4a5b-6c7d-8e9f0a1b2c3d", Email: "hungbv890123@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member124 = new(Id: "b9c0d1e2-3f4a-5b6c-7d8e-9f0a1b2c3d4e", Email: "huongdt901234@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);
        public static readonly UserSeedDataV2 Member125 = new(Id: "c0d1e2f3-4a5b-6c7d-8e9f-0a1b2c3d4e5f", Email: "khanhlv012345@fpt.edu.vn", Password: "Member123!", Role: "Member", IsSystem: true);

        public static IEnumerable<UserSeedDataV2> All =>
            new[] { Administrator, DefaultStaff, DefaultMember1, DefaultMember2, DefaultMember3, 
                    DefaultMember4, DefaultMember5, DefaultMember6, DefaultMember7, DefaultMember8, 
                    DefaultMember9, DefaultMember10, Member11, Member12, Member13, Member14, Member15,
                    Member16, Member17, Member18, Member19, Member20, Member21, Member22, Member23,
                    Member24, Member25, Member26, Member27, Member28, Member29, Member30, Member31,
                    Member32, Member33, Member34, Member35, Member36, Member37, Member38, Member39,
                    Member40, Member41, Member42, Member43, Member44, Member45, Member46, Member47,
                    Member48, Member49, Member50, Member51, Member52, Member53, Member54, Member55,
                    Member56, Member57, Member58, Member59, Member60, Member61, Member62, Member63,
                    Member64, Member65, Member66, Member67, Member68, Member69, Member70, Member71,
                    Member72, Member73, Member74, Member75, Member76, Member77, Member78, Member79,
                    Member80, Member81, Member82, Member83, Member84, Member85, Member86, Member87,
                    Member88, Member89, Member90, Member91, Member92, Member93, Member94, Member95,
                    Member96, Member97, Member98, Member99, Member100, Member101, Member102, Member103,
                    Member104, Member105, Member106, Member107, Member108, Member109, Member110, Member111,
                    Member112, Member113, Member114, Member115, Member116, Member117, Member118, Member119,
                    Member120, Member121, Member122, Member123, Member124, Member125 };
    }

    /// <summary>
    /// Default Groups seed data
    /// </summary>
    public static class DefaultGroups
    {
        public static readonly GroupSeedData Group1 = new(
            OrganizationId: 1,
            Name: "Lớp 5A",
            CreatedByUserId: "0576cb54-72b7-487d-83de-74e3e78c1050",
            Description: "Lớp 5A - Năm học 2024-2025",
            Code: "LOP5A",
            Grade: GroupGrade.Grade5
        );

        public static readonly GroupSeedData Group2 = new(
            OrganizationId: 1,
            Name: "Lớp 4B",
            CreatedByUserId: "0576cb54-72b7-487d-83de-74e3e78c1050",
            Description: "Lớp 4B - Năm học 2024-2025",
            Code: "LOP4B",
            Grade: GroupGrade.Grade4
        );

        public static readonly GroupSeedData Group3 = new(
            OrganizationId: 1,
            Name: "Lớp 3C",
            CreatedByUserId: "0576cb54-72b7-487d-83de-74e3e78c1050",
            Description: "Lớp 3C - Năm học 2024-2025",
            Code: "LOP3C",
            Grade: GroupGrade.Grade3
        );

        public static readonly GroupSeedData Group4 = new(
            OrganizationId: 1,
            Name: "Lớp 5B",
            CreatedByUserId: "0576cb54-72b7-487d-83de-74e3e78c1050",
            Description: "Lớp 5B - Năm học 2024-2025",
            Code: "LOP5B",
            Grade: GroupGrade.Grade5
        );

        public static readonly GroupSeedData Group5 = new(
            OrganizationId: 1,
            Name: "Lớp 4C",
            CreatedByUserId: "0576cb54-72b7-487d-83de-74e3e78c1050",
            Description: "Lớp 4C - Năm học 2024-2025",
            Code: "LOP4C",
            Grade: GroupGrade.Grade4
        );

        public static readonly GroupSeedData Group6 = new(
            OrganizationId: 1,
            Name: "Lớp 2A",
            CreatedByUserId: "0576cb54-72b7-487d-83de-74e3e78c1050",
            Description: "Lớp 2A - Năm học 2024-2025",
            Code: "LOP2A",
            Grade: GroupGrade.Grade2
        );

        public static readonly GroupSeedData Group7 = new(
            OrganizationId: 1,
            Name: "Lớp 1A",
            CreatedByUserId: "0576cb54-72b7-487d-83de-74e3e78c1050",
            Description: "Lớp 1A - Năm học 2024-2025",
            Code: "LOP1A",
            Grade: GroupGrade.Grade1
        );

        public static readonly GroupSeedData Group8 = new(
            OrganizationId: 1,
            Name: "Lớp 5C",
            CreatedByUserId: "0576cb54-72b7-487d-83de-74e3e78c1050",
            Description: "Lớp 5C - Năm học 2024-2025",
            Code: "LOP5C",
            Grade: GroupGrade.Grade5
        );

        public static readonly GroupSeedData Group9 = new(
            OrganizationId: 1,
            Name: "Lớp 4D",
            CreatedByUserId: "0576cb54-72b7-487d-83de-74e3e78c1050",
            Description: "Lớp 4D - Năm học 2024-2025",
            Code: "LOP4D",
            Grade: GroupGrade.Grade4
        );

        public static readonly GroupSeedData Group10 = new(
            OrganizationId: 1,
            Name: "Lớp 3D",
            CreatedByUserId: "0576cb54-72b7-487d-83de-74e3e78c1050",
            Description: "Lớp 3D - Năm học 2024-2025",
            Code: "LOP3D",
            Grade: GroupGrade.Grade3
        );

        public static readonly GroupSeedData Group11 = new(
            OrganizationId: 1,
            Name: "Lớp 2B",
            CreatedByUserId: "0576cb54-72b7-487d-83de-74e3e78c1050",
            Description: "Lớp 2B - Năm học 2024-2025",
            Code: "LOP2B",
            Grade: GroupGrade.Grade2
        );

        public static readonly GroupSeedData Group12 = new(
            OrganizationId: 1,
            Name: "Lớp 1B",
            CreatedByUserId: "0576cb54-72b7-487d-83de-74e3e78c1050",
            Description: "Lớp 1B - Năm học 2024-2025",
            Code: "LOP1B",
            Grade: GroupGrade.Grade1
        );

        public static IEnumerable<GroupSeedData> All =>
            new[] { Group1, Group2, Group3, Group4, Group5, Group6, Group7, Group8, Group9, Group10, Group11, Group12 };
    }

    /// <summary>
    /// Default OrganizationUsers seed data
    /// </summary>
    public static class DefaultOrganizationUsers
    {
        // Teachers
        public static readonly OrganizationUserSeedData Teacher1 = new(
            OrganizationId: 1,
            UserId: "ab6ffd2c-bab9-4f4a-ad46-b34179655b35",
            OrganizationRole: OrganizationRole.Teacher,
            SubscriptionOrderId: 1,
            GroupName: null,
            Bio: "Giáo viên Toán và Khoa học",
            TeacherSpecialization: "Toán, Khoa học"
        );

        public static readonly OrganizationUserSeedData Teacher2 = new(
            OrganizationId: 1,
            UserId: "0874973b-6fe5-427f-83e1-703780aa0bd5",
            OrganizationRole: OrganizationRole.Teacher,
            SubscriptionOrderId: 1,
            GroupName: null,
            Bio: "Giáo viên Công nghệ và Lập trình",
            TeacherSpecialization: "Công nghệ, Lập trình"
        );

        // Students
        public static readonly OrganizationUserSeedData Student1 = new(
            OrganizationId: 1,
            UserId: "c8d4e5f6-7a8b-9c0d-1e2f-3a4b5c6d7e8f",
            OrganizationRole: OrganizationRole.Student,
            SubscriptionOrderId: 1,
            GroupName: "Lớp 5A",
            Bio: null,
            StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2015, 3, 15), DateTimeKind.Utc),
            StudentMajor: "Khoa học Máy tính"
        );

        public static readonly OrganizationUserSeedData Student2 = new(
            OrganizationId: 1,
            UserId: "d9e5f6a7-8b9c-0d1e-2f3a-4b5c6d7e8f9a",
            OrganizationRole: OrganizationRole.Student,
            SubscriptionOrderId: 1,
            GroupName: "Lớp 5A",
            Bio: null,
            StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2015, 7, 22), DateTimeKind.Utc),
            StudentMajor: "Kỹ thuật"
        );

        public static readonly OrganizationUserSeedData Student3 = new(
            OrganizationId: 1,
            UserId: "e0f6a7b8-9c0d-1e2f-3a4b-5c6d7e8f9a0b",
            OrganizationRole: OrganizationRole.Student,
            SubscriptionOrderId: 1,
            GroupName: "Lớp 5A",
            Bio: null,
            StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2015, 11, 8), DateTimeKind.Utc),
            StudentMajor: "Toán học"
        );

        public static readonly OrganizationUserSeedData Student4 = new(
            OrganizationId: 1,
            UserId: "f1a7b8c9-0d1e-2f3a-4b5c-6d7e8f9a0b1c",
            OrganizationRole: OrganizationRole.Student,
            SubscriptionOrderId: 1,
            GroupName: "Lớp 4B",
            Bio: null,
            StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2016, 1, 10), DateTimeKind.Utc),
            StudentMajor: "Khoa học"
        );

        public static readonly OrganizationUserSeedData Student5 = new(
            OrganizationId: 1,
            UserId: "a2b8c9d0-1e2f-3a4b-5c6d-7e8f9a0b1c2d",
            OrganizationRole: OrganizationRole.Student,
            SubscriptionOrderId: 1,
            GroupName: "Lớp 4B",
            Bio: null,
            StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2016, 5, 18), DateTimeKind.Utc),
            StudentMajor: "Công nghệ"
        );

        public static readonly OrganizationUserSeedData Student6 = new(
            OrganizationId: 1,
            UserId: "b3c9d0e1-2f3a-4b5c-6d7e-8f9a0b1c2d3e",
            OrganizationRole: OrganizationRole.Student,
            SubscriptionOrderId: 1,
            GroupName: "Lớp 4B",
            Bio: null,
            StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2016, 9, 25), DateTimeKind.Utc),
            StudentMajor: "Lập trình"
        );

        public static readonly OrganizationUserSeedData Student7 = new(
            OrganizationId: 1,
            UserId: "c4d0e1f2-3a4b-5c6d-7e8f-9a0b1c2d3e4f",
            OrganizationRole: OrganizationRole.Student,
            SubscriptionOrderId: 1,
            GroupName: "Lớp 3C",
            Bio: null,
            StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2017, 2, 14), DateTimeKind.Utc),
            StudentMajor: "Robot"
        );

        public static readonly OrganizationUserSeedData Student8 = new(
            OrganizationId: 1,
            UserId: "d5e1f2a3-4b5c-6d7e-8f9a-0b1c2d3e4f5a",
            OrganizationRole: OrganizationRole.Student,
            SubscriptionOrderId: 1,
            GroupName: "Lớp 3C",
            Bio: null,
            StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2017, 6, 30), DateTimeKind.Utc),
            StudentMajor: "AI"
        );

        public static readonly OrganizationUserSeedData Teacher3 = new(
            OrganizationId: 1,
            UserId: "e6f2a3b4-5c6d-7e8f-9a0b-1c2d3e4f5a6b",
            OrganizationRole: OrganizationRole.Teacher,
            SubscriptionOrderId: 1,
            GroupName: null,
            Bio: "Giáo viên Vật lý và Hóa học",
            TeacherSpecialization: "Vật lý, Hóa học"
        );

        public static readonly OrganizationUserSeedData Teacher4 = new(
            OrganizationId: 1,
            UserId: "f7a3b4c5-6d7e-8f9a-0b1c-2d3e4f5a6b7c",
            OrganizationRole: OrganizationRole.Teacher,
            SubscriptionOrderId: 1,
            GroupName: null,
            Bio: "Giáo viên Sinh học và Môi trường",
            TeacherSpecialization: "Sinh học, Môi trường"
        );

        public static readonly OrganizationUserSeedData Student9 = new(
            OrganizationId: 1,
            UserId: "a8b4c5d6-7e8f-9a0b-1c2d-3e4f5a6b7c8d",
            OrganizationRole: OrganizationRole.Student,
            SubscriptionOrderId: 1,
            GroupName: "Lớp 5A",
            Bio: null,
            StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2015, 4, 20), DateTimeKind.Utc),
            StudentMajor: "Vật lý"
        );

        public static readonly OrganizationUserSeedData Student10 = new(
            OrganizationId: 1,
            UserId: "b9c5d6e7-8f9a-0b1c-2d3e-4f5a6b7c8d9e",
            OrganizationRole: OrganizationRole.Student,
            SubscriptionOrderId: 1,
            GroupName: "Lớp 5A",
            Bio: null,
            StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2015, 8, 12), DateTimeKind.Utc),
            StudentMajor: "Hóa học"
        );

        public static readonly OrganizationUserSeedData Student11 = new(
            OrganizationId: 1,
            UserId: "c0d6e7f8-9a0b-1c2d-3e4f-5a6b7c8d9e0f",
            OrganizationRole: OrganizationRole.Student,
            SubscriptionOrderId: 1,
            GroupName: "Lớp 5B",
            Bio: null,
            StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2015, 1, 5), DateTimeKind.Utc),
            StudentMajor: "Sinh học"
        );

        public static readonly OrganizationUserSeedData Student12 = new(
            OrganizationId: 1,
            UserId: "d1e7f8a9-0b1c-2d3e-4f5a-6b7c8d9e0f1a",
            OrganizationRole: OrganizationRole.Student,
            SubscriptionOrderId: 1,
            GroupName: "Lớp 5B",
            Bio: null,
            StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2015, 9, 18), DateTimeKind.Utc),
            StudentMajor: "Môi trường"
        );

        public static readonly OrganizationUserSeedData Student13 = new(
            OrganizationId: 1,
            UserId: "e2f8a9b0-1c2d-3e4f-5a6b-7c8d9e0f1a2b",
            OrganizationRole: OrganizationRole.Student,
            SubscriptionOrderId: 1,
            GroupName: "Lớp 5B",
            Bio: null,
            StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2015, 12, 25), DateTimeKind.Utc),
            StudentMajor: "Điện tử"
        );

        public static readonly OrganizationUserSeedData Student14 = new(
            OrganizationId: 1,
            UserId: "f3a9b0c1-2d3e-4f5a-6b7c-8d9e0f1a2b3c",
            OrganizationRole: OrganizationRole.Student,
            SubscriptionOrderId: 1,
            GroupName: "Lớp 4B",
            Bio: null,
            StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2016, 2, 8), DateTimeKind.Utc),
            StudentMajor: "Cơ khí"
        );

        public static readonly OrganizationUserSeedData Student15 = new(
            OrganizationId: 1,
            UserId: "a4b0c1d2-3e4f-5a6b-7c8d-9e0f1a2b3c4d",
            OrganizationRole: OrganizationRole.Student,
            SubscriptionOrderId: 1,
            GroupName: "Lớp 4B",
            Bio: null,
            StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2016, 6, 15), DateTimeKind.Utc),
            StudentMajor: "Tự động hóa"
        );

        public static readonly OrganizationUserSeedData Student16 = new(
            OrganizationId: 1,
            UserId: "b5c1d2e3-4f5a-6b7c-8d9e-0f1a2b3c4d5e",
            OrganizationRole: OrganizationRole.Student,
            SubscriptionOrderId: 1,
            GroupName: "Lớp 4C",
            Bio: null,
            StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2016, 10, 22), DateTimeKind.Utc),
            StudentMajor: "Năng lượng"
        );

        public static readonly OrganizationUserSeedData Student17 = new(
            OrganizationId: 1,
            UserId: "c6d2e3f4-5a6b-7c8d-9e0f-1a2b3c4d5e6f",
            OrganizationRole: OrganizationRole.Student,
            SubscriptionOrderId: 1,
            GroupName: "Lớp 4C",
            Bio: null,
            StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2016, 11, 30), DateTimeKind.Utc),
            StudentMajor: "Vật liệu"
        );

        public static readonly OrganizationUserSeedData Student18 = new(
            OrganizationId: 1,
            UserId: "d7e3f4a5-6b7c-8d9e-0f1a-2b3c4d5e6f7a",
            OrganizationRole: OrganizationRole.Student,
            SubscriptionOrderId: 1,
            GroupName: "Lớp 3C",
            Bio: null,
            StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2017, 3, 10), DateTimeKind.Utc),
            StudentMajor: "Thiết kế"
        );

        public static readonly OrganizationUserSeedData Student19 = new(
            OrganizationId: 1,
            UserId: "e8f4a5b6-7c8d-9e0f-1a2b-3c4d5e6f7a8b",
            OrganizationRole: OrganizationRole.Student,
            SubscriptionOrderId: 1,
            GroupName: "Lớp 3C",
            Bio: null,
            StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2017, 7, 20), DateTimeKind.Utc),
            StudentMajor: "Sáng tạo"
        );

        public static readonly OrganizationUserSeedData Student20 = new(
            OrganizationId: 1,
            UserId: "f9a5b6c7-8d9e-0f1a-2b3c-4d5e6f7a8b9c",
            OrganizationRole: OrganizationRole.Student,
            SubscriptionOrderId: 1,
            GroupName: "Lớp 2A",
            Bio: null,
            StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2018, 1, 15), DateTimeKind.Utc),
            StudentMajor: "Khoa học cơ bản"
        );

        public static readonly OrganizationUserSeedData Student21 = new(
            OrganizationId: 1,
            UserId: "a0b6c7d8-9e0f-1a2b-3c4d-5e6f7a8b9c0d",
            OrganizationRole: OrganizationRole.Student,
            SubscriptionOrderId: 1,
            GroupName: "Lớp 2A",
            Bio: null,
            StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2018, 5, 28), DateTimeKind.Utc),
            StudentMajor: "Toán ứng dụng"
        );

        public static readonly OrganizationUserSeedData Student22 = new(
            OrganizationId: 1,
            UserId: "b5c1d2e3-4f5a-6b7c-8d9e-0f1a2b3c4d5e",
            OrganizationRole: OrganizationRole.Student,
            SubscriptionOrderId: 1,
            GroupName: "Lớp 1A",
            Bio: null,
            StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2019, 2, 10), DateTimeKind.Utc),
            StudentMajor: "Khoa học tự nhiên"
        );

        public static readonly OrganizationUserSeedData Student23 = new(
            OrganizationId: 1,
            UserId: "c6d2e3f4-5a6b-7c8d-9e0f-1a2b3c4d5e6f",
            OrganizationRole: OrganizationRole.Student,
            SubscriptionOrderId: 1,
            GroupName: "Lớp 1A",
            Bio: null,
            StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2019, 8, 5), DateTimeKind.Utc),
            StudentMajor: "Khám phá khoa học"
        );

        public static readonly OrganizationUserSeedData Teacher5 = new(OrganizationId: 1, UserId: "1a2b3c4d-5e6f-7a8b-9c0d-1e2f3a4b5c6d", OrganizationRole: OrganizationRole.Teacher, SubscriptionOrderId: 1, GroupName: null, Bio: "Giáo viên Toán", TeacherSpecialization: "Toán");
        public static readonly OrganizationUserSeedData Teacher6 = new(OrganizationId: 1, UserId: "2b3c4d5e-6f7a-8b9c-0d1e-2f3a4b5c6d7e", OrganizationRole: OrganizationRole.Teacher, SubscriptionOrderId: 1, GroupName: null, Bio: "Giáo viên Lý", TeacherSpecialization: "Lý");
        public static readonly OrganizationUserSeedData Teacher7 = new(OrganizationId: 1, UserId: "3c4d5e6f-7a8b-9c0d-1e2f-3a4b5c6d7e8f", OrganizationRole: OrganizationRole.Teacher, SubscriptionOrderId: 1, GroupName: null, Bio: "Giáo viên Hóa", TeacherSpecialization: "Hóa");
        public static readonly OrganizationUserSeedData Teacher8 = new(OrganizationId: 1, UserId: "4d5e6f7a-8b9c-0d1e-2f3a-4b5c6d7e8f9a", OrganizationRole: OrganizationRole.Teacher, SubscriptionOrderId: 1, GroupName: null, Bio: "Giáo viên Sinh", TeacherSpecialization: "Sinh");
        public static readonly OrganizationUserSeedData Teacher9 = new(OrganizationId: 1, UserId: "5e6f7a8b-9c0d-1e2f-3a4b-5c6d7e8f9a0b", OrganizationRole: OrganizationRole.Teacher, SubscriptionOrderId: 1, GroupName: null, Bio: "Giáo viên Văn", TeacherSpecialization: "Văn");
        public static readonly OrganizationUserSeedData Teacher10 = new(OrganizationId: 1, UserId: "6f7a8b9c-0d1e-2f3a-4b5c-6d7e8f9a0b1c", OrganizationRole: OrganizationRole.Teacher, SubscriptionOrderId: 1, GroupName: null, Bio: "Giáo viên Anh", TeacherSpecialization: "Anh");
        public static readonly OrganizationUserSeedData Teacher11 = new(OrganizationId: 1, UserId: "7a8b9c0d-1e2f-3a4b-5c6d-7e8f9a0b1c2d", OrganizationRole: OrganizationRole.Teacher, SubscriptionOrderId: 1, GroupName: null, Bio: "Giáo viên Tin", TeacherSpecialization: "Tin");
        public static readonly OrganizationUserSeedData Teacher12 = new(OrganizationId: 1, UserId: "8b9c0d1e-2f3a-4b5c-6d7e-8f9a0b1c2d3e", OrganizationRole: OrganizationRole.Teacher, SubscriptionOrderId: 1, GroupName: null, Bio: "Giáo viên Công nghệ", TeacherSpecialization: "Công nghệ");
        public static readonly OrganizationUserSeedData Teacher13 = new(OrganizationId: 1, UserId: "9c0d1e2f-3a4b-5c6d-7e8f-9a0b1c2d3e4f", OrganizationRole: OrganizationRole.Teacher, SubscriptionOrderId: 1, GroupName: null, Bio: "Giáo viên Mỹ thuật", TeacherSpecialization: "Mỹ thuật");
        public static readonly OrganizationUserSeedData Teacher14 = new(OrganizationId: 1, UserId: "0d1e2f3a-4b5c-6d7e-8f9a-0b1c2d3e4f5a", OrganizationRole: OrganizationRole.Teacher, SubscriptionOrderId: 1, GroupName: null, Bio: "Giáo viên Thể dục", TeacherSpecialization: "Thể dục");
        public static readonly OrganizationUserSeedData Student24 = new(OrganizationId: 1, UserId: "1e2f3a4b-5c6d-7e8f-9a0b-1c2d3e4f5a6b", OrganizationRole: OrganizationRole.Student, SubscriptionOrderId: 1, GroupName: "Lớp 5A", Bio: null, StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2015, 1, 10), DateTimeKind.Utc), StudentMajor: "Khoa học Máy tính");
        public static readonly OrganizationUserSeedData Student25 = new(OrganizationId: 1, UserId: "2f3a4b5c-6d7e-8f9a-0b1c-2d3e4f5a6b7c", OrganizationRole: OrganizationRole.Student, SubscriptionOrderId: 1, GroupName: "Lớp 5A", Bio: null, StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2015, 2, 15), DateTimeKind.Utc), StudentMajor: "Kỹ thuật");
        public static readonly OrganizationUserSeedData Student26 = new(OrganizationId: 1, UserId: "3a4b5c6d-7e8f-9a0b-1c2d-3e4f5a6b7c8d", OrganizationRole: OrganizationRole.Student, SubscriptionOrderId: 1, GroupName: "Lớp 5B", Bio: null, StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2015, 3, 20), DateTimeKind.Utc), StudentMajor: "Toán học");
        public static readonly OrganizationUserSeedData Student27 = new(OrganizationId: 1, UserId: "4b5c6d7e-8f9a-0b1c-2d3e-4f5a6b7c8d9e", OrganizationRole: OrganizationRole.Student, SubscriptionOrderId: 1, GroupName: "Lớp 5B", Bio: null, StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2015, 4, 25), DateTimeKind.Utc), StudentMajor: "Vật lý");
        public static readonly OrganizationUserSeedData Student28 = new(OrganizationId: 1, UserId: "5c6d7e8f-9a0b-1c2d-3e4f-5a6b7c8d9e0f", OrganizationRole: OrganizationRole.Student, SubscriptionOrderId: 1, GroupName: "Lớp 5C", Bio: null, StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2015, 5, 5), DateTimeKind.Utc), StudentMajor: "Hóa học");
        public static readonly OrganizationUserSeedData Student29 = new(OrganizationId: 1, UserId: "6d7e8f9a-0b1c-2d3e-4f5a-6b7c8d9e0f1a", OrganizationRole: OrganizationRole.Student, SubscriptionOrderId: 1, GroupName: "Lớp 5C", Bio: null, StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2015, 6, 10), DateTimeKind.Utc), StudentMajor: "Sinh học");
        public static readonly OrganizationUserSeedData Student30 = new(OrganizationId: 1, UserId: "7e8f9a0b-1c2d-3e4f-5a6b-7c8d9e0f1a2b", OrganizationRole: OrganizationRole.Student, SubscriptionOrderId: 1, GroupName: "Lớp 4B", Bio: null, StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2016, 1, 15), DateTimeKind.Utc), StudentMajor: "Robot");
        public static readonly OrganizationUserSeedData Student31 = new(OrganizationId: 1, UserId: "8f9a0b1c-2d3e-4f5a-6b7c-8d9e0f1a2b3c", OrganizationRole: OrganizationRole.Student, SubscriptionOrderId: 1, GroupName: "Lớp 4B", Bio: null, StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2016, 2, 20), DateTimeKind.Utc), StudentMajor: "AI");
        public static readonly OrganizationUserSeedData Student32 = new(OrganizationId: 1, UserId: "9a0b1c2d-3e4f-5a6b-7c8d-9e0f1a2b3c4d", OrganizationRole: OrganizationRole.Student, SubscriptionOrderId: 1, GroupName: "Lớp 4C", Bio: null, StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2016, 3, 25), DateTimeKind.Utc), StudentMajor: "Lập trình");
        public static readonly OrganizationUserSeedData Student33 = new(OrganizationId: 1, UserId: "a0b1c2d3-4e5f-6a7b-8c9d-0e1f2a3b4c5d", OrganizationRole: OrganizationRole.Student, SubscriptionOrderId: 1, GroupName: "Lớp 4C", Bio: null, StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2016, 4, 5), DateTimeKind.Utc), StudentMajor: "Công nghệ");
        public static readonly OrganizationUserSeedData Student34 = new(OrganizationId: 1, UserId: "b1c2d3e4-5f6a-7b8c-9d0e-1f2a3b4c5d6e", OrganizationRole: OrganizationRole.Student, SubscriptionOrderId: 1, GroupName: "Lớp 4D", Bio: null, StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2016, 5, 10), DateTimeKind.Utc), StudentMajor: "Khoa học Máy tính");
        public static readonly OrganizationUserSeedData Student35 = new(OrganizationId: 1, UserId: "c2d3e4f5-6a7b-8c9d-0e1f-2a3b4c5d6e7f", OrganizationRole: OrganizationRole.Student, SubscriptionOrderId: 1, GroupName: "Lớp 4D", Bio: null, StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2016, 6, 15), DateTimeKind.Utc), StudentMajor: "Kỹ thuật");
        public static readonly OrganizationUserSeedData Student36 = new(OrganizationId: 1, UserId: "d3e4f5a6-7b8c-9d0e-1f2a-3b4c5d6e7f8a", OrganizationRole: OrganizationRole.Student, SubscriptionOrderId: 1, GroupName: "Lớp 3C", Bio: null, StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2017, 1, 20), DateTimeKind.Utc), StudentMajor: "Toán học");
        public static readonly OrganizationUserSeedData Student37 = new(OrganizationId: 1, UserId: "e4f5a6b7-8c9d-0e1f-2a3b-4c5d6e7f8a9b", OrganizationRole: OrganizationRole.Student, SubscriptionOrderId: 1, GroupName: "Lớp 3C", Bio: null, StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2017, 2, 25), DateTimeKind.Utc), StudentMajor: "Vật lý");
        public static readonly OrganizationUserSeedData Student38 = new(OrganizationId: 1, UserId: "f5a6b7c8-9d0e-1f2a-3b4c-5d6e7f8a9b0c", OrganizationRole: OrganizationRole.Student, SubscriptionOrderId: 1, GroupName: "Lớp 3D", Bio: null, StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2017, 3, 5), DateTimeKind.Utc), StudentMajor: "Hóa học");
        public static readonly OrganizationUserSeedData Student39 = new(OrganizationId: 1, UserId: "a6b7c8d9-0e1f-2a3b-4c5d-6e7f8a9b0c1d", OrganizationRole: OrganizationRole.Student, SubscriptionOrderId: 1, GroupName: "Lớp 3D", Bio: null, StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2017, 4, 10), DateTimeKind.Utc), StudentMajor: "Sinh học");
        public static readonly OrganizationUserSeedData Student40 = new(OrganizationId: 1, UserId: "b7c8d9e0-1f2a-3b4c-5d6e-7f8a9b0c1d2e", OrganizationRole: OrganizationRole.Student, SubscriptionOrderId: 1, GroupName: "Lớp 2A", Bio: null, StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2018, 1, 15), DateTimeKind.Utc), StudentMajor: "Robot");
        public static readonly OrganizationUserSeedData Student41 = new(OrganizationId: 1, UserId: "c8d9e0f1-2a3b-4c5d-6e7f-8a9b0c1d2e3f", OrganizationRole: OrganizationRole.Student, SubscriptionOrderId: 1, GroupName: "Lớp 2A", Bio: null, StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2018, 2, 20), DateTimeKind.Utc), StudentMajor: "AI");
        public static readonly OrganizationUserSeedData Student42 = new(OrganizationId: 1, UserId: "d9e0f1a2-3b4c-5d6e-7f8a-9b0c1d2e3f4a", OrganizationRole: OrganizationRole.Student, SubscriptionOrderId: 1, GroupName: "Lớp 2B", Bio: null, StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2018, 3, 25), DateTimeKind.Utc), StudentMajor: "Lập trình");
        public static readonly OrganizationUserSeedData Student43 = new(OrganizationId: 1, UserId: "e0f1a2b3-4c5d-6e7f-8a9b-0c1d2e3f4a5b", OrganizationRole: OrganizationRole.Student, SubscriptionOrderId: 1, GroupName: "Lớp 2B", Bio: null, StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2018, 4, 5), DateTimeKind.Utc), StudentMajor: "Công nghệ");
        public static readonly OrganizationUserSeedData Student44 = new(OrganizationId: 1, UserId: "f1a2b3c4-5d6e-7f8a-9b0c-1d2e3f4a5b6c", OrganizationRole: OrganizationRole.Student, SubscriptionOrderId: 1, GroupName: "Lớp 1A", Bio: null, StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2019, 1, 10), DateTimeKind.Utc), StudentMajor: "Khoa học Máy tính");
        public static readonly OrganizationUserSeedData Student45 = new(OrganizationId: 1, UserId: "a2b3c4d5-6e7f-8a9b-0c1d-2e3f4a5b6c7d", OrganizationRole: OrganizationRole.Student, SubscriptionOrderId: 1, GroupName: "Lớp 1A", Bio: null, StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2019, 2, 15), DateTimeKind.Utc), StudentMajor: "Kỹ thuật");
        public static readonly OrganizationUserSeedData Student46 = new(OrganizationId: 1, UserId: "b3c4d5e6-7f8a-9b0c-1d2e-3f4a5b6c7d8e", OrganizationRole: OrganizationRole.Student, SubscriptionOrderId: 1, GroupName: "Lớp 1B", Bio: null, StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2019, 3, 20), DateTimeKind.Utc), StudentMajor: "Toán học");
        public static readonly OrganizationUserSeedData Student47 = new(OrganizationId: 1, UserId: "c4d5e6f7-8a9b-0c1d-2e3f-4a5b6c7d8e9f", OrganizationRole: OrganizationRole.Student, SubscriptionOrderId: 1, GroupName: "Lớp 1B", Bio: null, StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2019, 4, 25), DateTimeKind.Utc), StudentMajor: "Vật lý");
        public static readonly OrganizationUserSeedData Student48 = new(OrganizationId: 1, UserId: "d5e6f7a8-9b0c-1d2e-3f4a-5b6c7d8e9f0a", OrganizationRole: OrganizationRole.Student, SubscriptionOrderId: 1, GroupName: "Lớp 5A", Bio: null, StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2015, 7, 1), DateTimeKind.Utc), StudentMajor: "Hóa học");
        public static readonly OrganizationUserSeedData Student49 = new(OrganizationId: 1, UserId: "e6f7a8b9-0c1d-2e3f-4a5b-6c7d8e9f0a1b", OrganizationRole: OrganizationRole.Student, SubscriptionOrderId: 1, GroupName: "Lớp 5B", Bio: null, StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2015, 8, 5), DateTimeKind.Utc), StudentMajor: "Sinh học");
        public static readonly OrganizationUserSeedData Student50 = new(OrganizationId: 1, UserId: "f7a8b9c0-1d2e-3f4a-5b6c-7d8e9f0a1b2c", OrganizationRole: OrganizationRole.Student, SubscriptionOrderId: 1, GroupName: "Lớp 5C", Bio: null, StudentDateOfBirth: DateTime.SpecifyKind(new DateTime(2015, 9, 10), DateTimeKind.Utc), StudentMajor: "Robot");

        public static IEnumerable<OrganizationUserSeedData> All =>
            new[] { Teacher1, Teacher2, Teacher3, Teacher4, Teacher5, Teacher6, Teacher7, Teacher8, Teacher9, Teacher10, Teacher11, Teacher12, Teacher13, Teacher14,
                    Student1, Student2, Student3, Student4, Student5, Student6, Student7, Student8, Student9, Student10, Student11, Student12, Student13, Student14, Student15,
                    Student16, Student17, Student18, Student19, Student20, Student21, Student22, Student23, Student24, Student25, Student26, Student27, Student28, Student29, Student30,
                    Student31, Student32, Student33, Student34, Student35, Student36, Student37, Student38, Student39, Student40, Student41, Student42, Student43, Student44, Student45,
                    Student46, Student47, Student48, Student49, Student50 };
    }

    /// <summary>
    /// OAuth/OpenIddict default configuration
    /// </summary>
    public static class OAuth
    {
        public static readonly string[] DefaultScopes =
        {
            "openid",
            "profile",
            "email",
            "roles",
            "stemify-api",
        };

        public static readonly ApplicationSeedData[] DefaultApplications =
        {
            new(
                Name: "STEMify Web Client",
                ClientId: "stemify-web",
                Type: "public",
                RedirectUris: new[] { "https://localhost:3000/api/auth/callback/oidc" },
                PostLogoutRedirectUris: new[] { "https://localhost:3000/" }
            ),
            new(
                Name: "STEMify Web Client Production",
                ClientId: "stemify-web-production",
                Type: "public",
                RedirectUris: new[] { "https://www.stemifi.com/api/auth/callback/oidc" },
                PostLogoutRedirectUris: new[] { "https://www.stemifi.com/" }
            ),
            new(
                Name: "STEMify Mobile App",
                ClientId: "stemify-mobile",
                Type: "public",
                RedirectUris: new[] { "stemify://auth/callback" },
                PostLogoutRedirectUris: new[] { "stemify://logout" }
            ),
            new(
                Name: "STEMify API Client",
                ClientId: "stemify-api",
                Type: "confidential",
                RedirectUris: new[] { "https://localhost:7002/signin-oidc" },
                PostLogoutRedirectUris: new[] { "https://localhost:7002/signout-oidc" }
            ),
        };
    }
}

/// <summary>
/// Value object for user seed data
/// Immutable and contains validation rules
/// </summary>
/// <param name="Email">User email address</param>
/// <param name="Password">Default password</param>
/// <param name="Role">User role</param>
/// <param name="IsSystem">Whether this is a system-generated user</param>
public record UserSeedData(string Email, string Password, string Role, bool IsSystem = false)
{
    /// <summary>
    /// Validate seed data according to domain rules
    /// </summary>
    public bool IsValid()
    {
        return !string.IsNullOrEmpty(Email)
            && Email.Contains('@')
            && !string.IsNullOrEmpty(Password)
            && Password.Length >= 8
            && !string.IsNullOrEmpty(Role);
    }

    /// <summary>
    /// Get display name for logging
    /// </summary>
    public string DisplayName => $"{Role} ({Email})";
}

/// <summary>
/// Value object for user seed data
/// Immutable and contains validation rules
/// </summary>
/// <param name="Id">User Id</param>
/// <param name="Email">User email address</param>
/// <param name="Password">Default password</param>
/// <param name="Role">User role</param>
/// <param name="IsSystem">Whether this is a system-generated user</param>
public record UserSeedDataV2(string Id, string Email, string Password, string Role, bool IsSystem = false)
{
    /// <summary>
    /// Validate seed data according to domain rules
    /// </summary>
    public bool IsValid()
    {
        return !string.IsNullOrEmpty(Email)
            && Email.Contains('@')
            && !string.IsNullOrEmpty(Password)
            && Password.Length >= 8
            && !string.IsNullOrEmpty(Role);
    }

    /// <summary>
    /// Get display name for logging
    /// </summary>
    public string DisplayName => $"{Role} ({Email})";
}

/// <summary>
/// Value object for OAuth application seed data
/// </summary>
/// <param name="Name">Application name</param>
/// <param name="ClientId">OAuth client ID</param>
/// <param name="Type">Application type (public/confidential)</param>
/// <param name="RedirectUris">Allowed redirect URIs</param>
/// <param name="PostLogoutRedirectUris">Post-logout redirect URIs</param>
public record ApplicationSeedData(
    string Name,
    string ClientId,
    string Type,
    string[] RedirectUris,
    string[] PostLogoutRedirectUris
);

public record GroupSeedData(
    int OrganizationId,
    string Name,
    string CreatedByUserId,
    string? Description = null,
    string? Code = null,
    GroupGrade? Grade = null
);

public record OrganizationUserSeedData(
    int OrganizationId,
    string UserId,
    OrganizationRole OrganizationRole,
    int SubscriptionOrderId,
    string? GroupName = null,
    string? Bio = null,
    DateTime? StudentDateOfBirth = null,
    string? StudentMajor = null,
    string? TeacherSpecialization = null
);
