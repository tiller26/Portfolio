namespace MyPortfolio.Models;

public record Project(
    int Id,
    string Title,
    string Description,
    string Image,
    string[] Tags,
    string Code,
    string Category);

public record FeaturedProject(
    string Title,
    string Description,
    string Image,
    string[] Tags,
    string Code);

public record TechStackItem(string Name, int Proficiency);

public record AboutSkill(string Name, string Level);

public record EducationEntry(
    string Institution,
    string Degree,
    string Field,
    string Duration,
    string Location,
    string Cgpa,
    string[] Details);

public record Certification(string Name, string Issuer, string Date, string Description);

public record ResumeEducation(
    string Institution,
    string Degree,
    string Field,
    string Duration,
    string Gpa,
    string Location,
    string[] KeyCourses);

public record Experience(
    string Position,
    string Company,
    string Duration,
    string Description,
    string[] Responsibilities);

public record ResumeProject(
    string Title,
    string Description,
    string[] Technologies,
    string Duration,
    string Type,
    string[] Accomplishments);

public record ResumeCertification(
    string Name,
    string Issuer,
    string Date,
    string Skills,
    string Credential);

public record SoftSkill(string Skill, string Description);

public record ResumeHighlight(string Title, string Description, string Icon);

public record TechnicalSkill(string Name, string Category, string Color, string BgClass, string Icon);

public record InfoList(string Title, string Icon, string BulletIcon, string[] Items);
