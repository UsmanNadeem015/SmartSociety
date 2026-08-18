/*
    SmartSociety
    Sample / Dummy Data

    Run SmartSocietyDatabase.sql first.

    ASP.NET Identity users and roles should be created
    through the application's seeding code.
*/

USE SmartSocietyDb;
GO


-- ============================================
-- FLATS
-- ============================================

INSERT INTO Flats
(
    BlockName,
    FlatNumber,
    OccupancyType
)
VALUES
('Block A', 'A-101', 'Owner'),
('Block A', 'A-102', 'Rented'),
('Block B', 'B-201', 'Owner'),
('Block B', 'B-202', 'Vacant');
GO


-- ============================================
-- AMENITIES
-- ============================================

INSERT INTO Amenities
(
    Name,
    Description
)
VALUES
(
    'Community Hall',
    'Hall available for society events and gatherings.'
),
(
    'Gym',
    'Fitness facility available for residents.'
),
(
    'Sports Ground',
    'Outdoor area for sports and recreational activities.'
);
GO


-- ============================================
-- EMERGENCY CONTACTS
-- ============================================

INSERT INTO EmergencyContacts
(
    Name,
    PhoneNumber,
    Description,
    IsActive
)
VALUES
(
    'Police',
    '15',
    'Emergency police assistance',
    1
),
(
    'Ambulance',
    '115',
    'Emergency ambulance service',
    1
),
(
    'Fire Brigade',
    '16',
    'Fire emergency service',
    1
);
GO


-- ============================================
-- NOTICES
-- ============================================

INSERT INTO Notices
(
    Title,
    Description,
    CreatedAt,
    IsPublished
)
VALUES
(
    'Water Supply Maintenance',
    'Water supply will be temporarily unavailable due to scheduled maintenance.',
    GETDATE(),
    1
);
GO


-- ============================================
-- POLLS
-- ============================================

INSERT INTO Polls
(
    Question,
    Options,
    CreatedAt,
    IsActive
)
VALUES
(
    'Should additional CCTV cameras be installed?',
    'Yes,No',
    GETDATE(),
    1
);
GO