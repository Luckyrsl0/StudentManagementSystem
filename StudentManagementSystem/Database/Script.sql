USE studentmanagementsystem;

-- =====================================================
-- USER HIERARCHY (abstract User -> Administrator / RegistrarStaff)
-- Each subclass shares its primary key with users.userId
-- =====================================================

DELIMITER $$

CREATE TRIGGER trg_students_before_insert
BEFORE INSERT ON students
FOR EACH ROW
BEGIN
    IF NEW.registeredBy IS NULL AND @current_user_id IS NOT NULL THEN
        SET NEW.registeredBy = @current_user_id;
    END IF;
END$$

DELIMITER ;

CREATE TABLE users (
    userId INT AUTO_INCREMENT NOT NULL PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    passwordHash VARCHAR(255) NOT NULL,
    role VARCHAR(50) NOT NULL
);

CREATE TABLE Administrator (
    userId INT PRIMARY KEY,
    adminCode VARCHAR(50) NOT NULL UNIQUE,
    CONSTRAINT fk_administrator_user
        FOREIGN KEY (userId) REFERENCES users(userId)
        ON DELETE CASCADE
        ON UPDATE CASCADE
);

CREATE TABLE RegistrarStaff (
    userId INT PRIMARY KEY,
    employeeNo VARCHAR(50) NOT NULL UNIQUE,
    office VARCHAR(100) NOT NULL,
    CONSTRAINT fk_registrarstaff_user
        FOREIGN KEY (userId) REFERENCES users(userId)
        ON DELETE CASCADE
        ON UPDATE CASCADE
);

CREATE TABLE Students (
    studentId VARCHAR(20) NOT NULL PRIMARY KEY,
    firstName VARCHAR(100) NOT NULL,
    lastName VARCHAR(100) NOT NULL,
    birthDate DATE NOT NULL,
    program VARCHAR(100) NOT NULL,
    yearLevel INT NOT NULL,
    email VARCHAR(150) NOT NULL UNIQUE,
    registeredBy INT NULL,
    CONSTRAINT chk_student_yearlevel CHECK (yearLevel BETWEEN 1 AND 6),
    CONSTRAINT fk_student_registeredby
        FOREIGN KEY (registeredBy) REFERENCES users(userId)
        ON DELETE SET NULL
        ON UPDATE CASCADE
);