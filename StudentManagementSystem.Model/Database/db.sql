-- ตารางนักศึกษา
CREATE TABLE Student (
StudentID SERIAL PRIMARY KEY,
Name VARCHAR(100) NOT NULL,
Major VARCHAR(50) NOT NULL,
GPA NUMERIC(3,2) CHECK (GPA >= 0 AND GPA <= 4),
PasswordHash VARCHAR(255),
CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);


-- ตาราง log การทำงาน
CREATE TABLE StudentLog (
LogID SERIAL PRIMARY KEY,
StudentID INT NOT NULL,
Action VARCHAR(50) NOT NULL,
ActionBy VARCHAR(50) NOT NULL,
ActionAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);


-- Sample Data
INSERT INTO Student (Name, Major, GPA) VALUES
('Somchai','Computer Science',3.6),
('Somsri','Information Technology',3.2);