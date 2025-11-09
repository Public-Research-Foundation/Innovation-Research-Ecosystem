-- Sample data for Innovasjon Forskning Stiftelsen database
-- This file contains sample data for development and testing

-- Insert sample users
INSERT INTO Users (Email, FirstName, LastName, UserType, CreatedAt, IsActive) 
VALUES 
('ola.nordmann@example.com', 'Ola', 'Nordmann', 1, GETUTCDATE(), 1),
('kari.larsen@example.com', 'Kari', 'Larsen', 2, GETUTCDATE(), 1),
('per.hansen@example.com', 'Per', 'Hansen', 1, GETUTCDATE(), 1);

-- Insert sample competitions
INSERT INTO Competitions (Title, Description, CompetitionType, StartDate, EndDate, CreatedByUserId, Status, Rules)
VALUES 
('30-Day Fitness Challenge', 'Complete 30 days of consistent workouts', 1, GETUTCDATE(), DATEADD(DAY, 30, GETUTCDATE()), 2, 3, 'Complete at least 30 minutes of exercise daily'),
('Nutrition Planning Competition', 'Create the best weekly nutrition plan', 2, GETUTCDATE(), DATEADD(DAY, 14, GETUTCDATE()), 2, 3, 'Plan must include breakfast, lunch, and dinner');

-- Insert sample user profiles
INSERT INTO UserProfiles (UserId, Bio, Specialization, FitnessLevel)
VALUES 
(1, 'Fitness enthusiast passionate about strength training', 'Strength Training', 'Intermediate'),
(2, 'Certified personal trainer with 5 years experience', 'Personal Training', 'Expert'),
(3, 'Yoga practitioner and meditation guide', 'Yoga & Mindfulness', 'Beginner');

