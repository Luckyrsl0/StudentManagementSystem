CREATE DATABASE IF NOT EXISTS studentmanagementsystem;
USE studentmanagementsystem;

CREATE TABLE IF NOT EXISTS users (
    userId INT AUTO_INCREMENT NOT NULL PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    passwordHash VARCHAR(255) NOT NULL,
    role VARCHAR(50) NOT NULL
);

CREATE TABLE IF NOT EXISTS Administrator (
    userId INT PRIMARY KEY,
    adminCode VARCHAR(50) NOT NULL UNIQUE,
    CONSTRAINT fk_administrator_user
        FOREIGN KEY (userId) REFERENCES users(userId)
        ON DELETE CASCADE
        ON UPDATE CASCADE
);

CREATE TABLE IF NOT EXISTS RegistrarStaff (
    userId INT PRIMARY KEY,
    employeeNo VARCHAR(50) NOT NULL UNIQUE,
    office VARCHAR(100) NOT NULL,
    CONSTRAINT fk_registrarstaff_user
        FOREIGN KEY (userId) REFERENCES users(userId)
        ON DELETE CASCADE
        ON UPDATE CASCADE
);

CREATE TABLE IF NOT EXISTS Students (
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

CREATE TABLE IF NOT EXISTS Courses (
    courseId INT AUTO_INCREMENT NOT NULL PRIMARY KEY,
    courseCode VARCHAR(20) NOT NULL UNIQUE,
    courseName VARCHAR(150) NOT NULL,
    description VARCHAR(255) NULL,
    units INT NOT NULL DEFAULT 3,
    department VARCHAR(100) NULL,
    createdBy INT NULL,
    CONSTRAINT chk_course_units CHECK (units BETWEEN 1 AND 12),
    CONSTRAINT fk_course_createdby
        FOREIGN KEY (createdBy) REFERENCES users(userId)
        ON DELETE SET NULL
        ON UPDATE CASCADE
);

CREATE TABLE IF NOT EXISTS Enrollments (
    enrollmentId INT AUTO_INCREMENT NOT NULL PRIMARY KEY,
    studentId VARCHAR(20) NOT NULL,
    courseId INT NOT NULL,
    schoolYear VARCHAR(20) NOT NULL,
    semester VARCHAR(20) NOT NULL,
    status VARCHAR(20) NOT NULL DEFAULT 'Enrolled',
    enrollmentDate DATE NOT NULL,
    enrolledBy INT NULL,
    CONSTRAINT uq_enrollment_student_course_term
        UNIQUE (studentId, courseId, schoolYear, semester),
    CONSTRAINT chk_enrollment_semester
        CHECK (semester IN ('1st Semester', '2nd Semester', 'Summer')),
    CONSTRAINT chk_enrollment_status
        CHECK (status IN ('Enrolled', 'Completed', 'Dropped')),
    CONSTRAINT fk_enrollment_student
        FOREIGN KEY (studentId) REFERENCES Students(studentId)
        ON DELETE CASCADE
        ON UPDATE CASCADE,
    CONSTRAINT fk_enrollment_course
        FOREIGN KEY (courseId) REFERENCES Courses(courseId)
        ON DELETE RESTRICT
        ON UPDATE CASCADE,
    CONSTRAINT fk_enrollment_enrolledby
        FOREIGN KEY (enrolledBy) REFERENCES users(userId)
        ON DELETE SET NULL
        ON UPDATE CASCADE
);

DROP TRIGGER IF EXISTS trg_enrollments_before_insert;

DELIMITER $$

CREATE TRIGGER trg_enrollments_before_insert
BEFORE INSERT ON Enrollments
FOR EACH ROW
BEGIN
    IF NEW.enrolledBy IS NULL AND @current_user_id IS NOT NULL THEN
        SET NEW.enrolledBy = @current_user_id;
    END IF;
END$$

DELIMITER ;

DROP TRIGGER IF EXISTS trg_courses_before_insert;

DELIMITER $$

CREATE TRIGGER trg_courses_before_insert
BEFORE INSERT ON Courses
FOR EACH ROW
BEGIN
    IF NEW.createdBy IS NULL AND @current_user_id IS NOT NULL THEN
        SET NEW.createdBy = @current_user_id;
    END IF;
END$$

DELIMITER ;

DROP TRIGGER IF EXISTS trg_students_before_insert;

DELIMITER $$

CREATE TRIGGER trg_students_before_insert
BEFORE INSERT ON Students
FOR EACH ROW
BEGIN
    IF NEW.registeredBy IS NULL AND @current_user_id IS NOT NULL THEN
        SET NEW.registeredBy = @current_user_id;
    END IF;
END$$

DELIMITER ;