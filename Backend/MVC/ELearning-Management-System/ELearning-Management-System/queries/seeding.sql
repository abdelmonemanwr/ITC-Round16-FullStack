-- 1. Seed Instructors first (so Departments.ManagerId can reference valid Instructor Ids)
INSERT INTO Instructors (Email, PhoneNumber, Name, ImageUrl, Salary, IsDeleted, CreatedAt)
VALUES
    ('ahmed.hassan@lms.edu', '+201001234567', 'Dr. Ahmed Hassan', 'ahmed.jpg', 35000.00, 0, GETUTCDATE()),
    ('mona.elsayed@lms.edu', '+201002345678', 'Dr. Mona El-Sayed', 'mona.jpg', 38000.00, 0, GETUTCDATE()),
    ('omar.mahmoud@lms.edu', '+201003456789', 'Dr. Omar Mahmoud', 'omar.jpg', 32000.00, 0, GETUTCDATE()),
    ('sara.ibrahim@lms.edu', '+201004567890', 'Prof. Sara Ibrahim', 'sara.jpg', 42000.00, 0, GETUTCDATE());
GO

-- 2. Seed Departments (referencing Instructor Ids for ManagerId)
-- Adjust ManagerId values below if your Instructors table uses GUIDs, custom IDs, or non-1..4 identities.
INSERT INTO Departments (Name, Location, ManagerId, IsDeleted, CreatedAt)
VALUES
    ('Computer Science', 'Building A - Floor 2', 2, 0, GETUTCDATE()),
    ('Information Systems', 'Building A - Floor 3', 3, 0, GETUTCDATE()),
    ('Software Engineering', 'Building B - Floor 1', 4, 0, GETUTCDATE()),
    ('Artificial Intelligence', 'Building B - Floor 4', 5, 0, GETUTCDATE());
GO

-- 3. Seed Students (referencing Department Ids via DeptId)
INSERT INTO Students (Email, PhoneNumber, Name, Address, ImageUrl, DeptId, IsDeleted, CreatedAt)
VALUES
    ('youssef.ali@student.edu', '+201111111111', 'Youssef Ali', '15 Nasr Road, Cairo', 'youssef.jpg', 3, 0, GETUTCDATE()),
    ('nour.khaled@student.edu', '+201122222222', 'Nour Khaled', '42 Maadi Corniche, Cairo', 'nour.jpg', 3, 0, GETUTCDATE()),
    ('karim.tarek@student.edu', '+201133333333', 'Karim Tarek', '8 Dokki Street, Giza', 'karim.jpg', 4, 0, GETUTCDATE()),
    ('salma.adel@student.edu', '+201144444444', 'Salma Adel', '27 Smouha, Alexandria', 'salma.jpg', 5, 0, GETUTCDATE()),
    ('ziad.mostafa@student.edu', '+201155555555', 'Ziad Mostafa', '10 Tagamoa El Khames, New Cairo', 'ziad.jpg', 6, 0, GETUTCDATE());
GO





select * from Departments
select * from Instructors