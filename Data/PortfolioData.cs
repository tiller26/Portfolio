using MyPortfolio.Models;
using System.Runtime.InteropServices.Java;

namespace MyPortfolio.Data;

/// <summary>
/// All portfolio content lives here. Edit this file to personalise the site.
/// </summary>
public static class SiteInfo
{
    public const string Name = "Temoso Matlokotsi";
    public const string Initials = "TEM.";
    public const string Email = "matlokotsi26@gmail.com";
    public const string Location = "South Africa, Gauteng, Alberton";
    public const string GitHub = "https://github.com/tiller26/";
    public const string LinkedIn = "www.linkedin.com/in/temoso-matlokotsi-3951481b7";
    public const string FooterBlurb =
        "Building innovative digital solutions with a focus on clean, efficient code and exceptional user experiences.";

    public static readonly (string Text, string Href)[] NavLinks =
    {
        ("Home", ""),
        ("About", "about"),
        ("Academics", "academics"),
        ("Projects", "projects"),
        ("Resume", "resume"),
        ("Contact", "contact"),
    };

    public static readonly string[] HeroPhrases =
    {
        "Full Stack Developer",
        "AI & ML Enthusiast",
        "Web Developer",
        "Python Developer",
        "Java Developer",
    };
}

public static class PortfolioData
{
    // ---------------------------------------------------------------- Home
    public static readonly FeaturedProject[] FeaturedProjects =
    {
        new("Batch Emergency Routing on a Flood Disrupted Road Network",
            "A system to find the fastest emergency routes through flood-damaged roads, using parallel computing to solve many route requests at once.",
            "https://digitfms.co.za/wp-content/uploads/2026/05/flood-road-closures-fleet-south-africa-2026-1536x864.webp",
            new[] { "C++", "MPI", "Parallel Computing", "Dijkstra's Algorithm", "A* Search", "Delta-Stepping", "Graph Algorithms", "Python","OpenStreetMap" },
            "https://github.com/tiller26/Batch-Emergency-Routing-on-a-Flood-Disrupted-Road-Network.git"),
        new("Generative Modelling for Anomaly detection",
            "A system to detect and locate defects in product images using AI-based image reconstruction.",
            "https://media.springernature.com/lw685/springer-static/image/art%3A10.1038%2Fs41467-025-56321-y/MediaObjects/41467_2025_56321_Fig2_HTML.png",
            new[] { "Python", "PyTorch", "NumPy", "PyQt5", "Neural Networks" },
            "https://github.com/tiller26/Generative-Modelling-for-Anomaly-Detection.git"),
        new("Artis at Auction",
            "An e-commerce website that sells art through an action",
            "https://www.aber.ac.uk/en/lifelong-learning/art-design/image-menu/file---2024-07-17T125953.328.jpg",
            new[] { ".Net", "C#", "SQL-Server", "E-commerce" },
            "https://github.com/tiller26/Artis-At-Auction.git"),
    };

    public static readonly TechStackItem[] TechStack =
    {
        new("Python", 80),
        new("Java", 85),
        new("JavaScript", 80),
        new("React.js", 80),
        new("Node.js", 80),
        new("c++", 85),
        new("c#", 80),
        new("Visual Basic", 85),
        new("SQL", 85),
        new("Assembly x86", 75),
    };

    // (icon, title, description) cards in the hero panel; the last value is the grid span class.
    public static readonly (string Icon, string Title, string Description, string Span)[] HeroSkillCards =
    {
        ("code", "Python", "Intermediate Level", "c3"),
        ("file-code", "JavaScript", "Frontend & backend development", "c3"),
        ("globe", "React.js", "UI Library", "c2"),
        ("database", "SQL", "Database", "c2"),
        ("terminal", "C++", "Game development", "c2"),
        ("server", "Node.js", "Backend development", "c3"),
        ("tv", "UI/UX Design", "Interface design & prototyping", "c3"),
        ("git-branch", "AI & Machine Learning", "Model development & deployment", "c3"),
        ("code", "Java", "Desktop Applications ", "c3"),
    };

    // ---------------------------------------------------------------- About
    public static readonly AboutSkill[] AboutSkills =
    {
        new("Python", "Intermediate"),
        new("JavaScript", "Advanced"),
        new("React.js", "Intermediate"),
        new("Node.js", "Intermediate"),
        new("JAVA", "Advanced"),
        new("C++", "Advanced"),
        new("Machine Learning", "Intermediate"),
        new("C#", "Intermediate"),
        new("AI", "Intermediate"),
        new("Visual Basic", "Intermediate"),
    };

    public static readonly InfoList[] AboutInfoLists =
    {
        new("Personal Interests", "user", "heart", new[]
        {
            "Exploring new technologies", "Solving algorithmic challenges",
            "Reading Books", "Web development projects",
        }),
        new("Coding Philosophy", "code", "coffee", new[]
        {
            "Clean and maintainable code", "Focus on user experience",
            "Continuous learning and improvement", "Building with scalability in mind",
        }),
        new("Education Journey", "graduation-cap", "book-open", new[]
        {
            "Computer Science fundamentals", "Data structures and algorithms",
            "Machine learning and AI", "Web development",
        }),
        new("Future Goals", "book-open", "graduation-cap", new[]
        {
            "Mastering advanced AI techniques", "Building impactful web applications",
            "Contributing to open-source projects",
        }),
    };

    // ------------------------------------------------------------- Academics
    public static readonly EducationEntry[] Education =
    {
        new("University of Johannesburg",
            "Bachelor of Science in IT",
            "Computer Science & Informatics",
            "2023 - 2025", "Gauteng, Johannesburg", "Complete",
            new[]
            {
                "Specializing in Computer Science and Informatics",
                "Key courses include Data Structures and Algorithms, Database Design, Object Oriented Programming, Data Communication, Software Engineering, Operating Systems",
                "Actively participating in research projects related to Games, AI/ML and E-commerce",
            }),
        new("University of Johannesburg",
            "Bachelor of Science Hons",
            "Computer Science",
            "2026 - Present", "Gauteng, Johannesburg", "In Progress",
            new[]
            {
                "Specializing in Artificial Intelligence and Machine Learning",
                "Key courses include Artificial Intelligence(Agentic AI), Advance Artificial Intelligence(Generative Models), Optimisation, Big Data Analytics, Data Communication, Parallel Programming",
                "Actively participating in research projects related to AI/ML",
            }),
        
    };

    public static readonly Certification[] Certifications =
    {
        new("AWS Educate Machine Learning Foundations", "Udacity", "2025",
            "Comprehensive course covering machine learning foundations."),
        new("Introducing Generative AI with AWS", "Udacity", "2025",
            "Introduction training on building generative AI models in AWS cloud."),  
    };

    public static readonly string[] CourseHighlights =
    {
        "Data Structures and Algorithms", "Machine Learning", "Artificial Intelligence",
        "Database Design", "Data Communication(Networks)", "Operating Systems",
        "Web Development(E-Commerce)", "Software Engineering", "Parallel Programming", "Big data Analytics",
        "Object Oriented Programming", "Advanced artificial Intelligence", "Calculus(I, II, III)", "Linear algebra",
        "Applied Mathematics", "Electrotechnics", "Optimisation(Heuristics)"
    };

    // -------------------------------------------------------------- Projects 
    public static readonly Project[] Projects =
    {
        new(1, "Batch Emergency Routing on a Flood Disrupted Road Network",
            "A system to find the fastest emergency routes through flood-damaged roads, using parallel computing to solve many route requests at once.",
            "https://digitfms.co.za/wp-content/uploads/2026/05/flood-road-closures-fleet-south-africa-2026-1536x864.webp",
            new[] { "C++", "MPI", "Parallel Computing", "Dijkstra's Algorithm", "A* Search", "Delta-Stepping", "Graph Algorithms", "Python","OpenStreetMap" },
            "https://github.com/tiller26/Batch-Emergency-Routing-on-a-Flood-Disrupted-Road-Network.git", "ai"),
        new(2, "Evolving Painterly Approximaximations of Photographs",
            "A genetic algorithm that recreates a photograph as a painting by evolving many translucent brush strokes, starting them with colours and directions taken from the photo, and working from big shapes down to fine detail.",
            "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSOP6YlrugHDmVKGX7sTZvOezFXDDIwB1w8qBnQBD28Nh1MOkO1D07EyVMx&s=10",
            new[] { "Java 21", "JavaFX", "Java2D", "Java Parallel Streams", "Genetic Algorithm", "Multi-Resolution Fitness", "Sobel Edge Detection"},
            "https://github.com/tiller26/Evolving-Painterly-Approximations-of-Photographs.git", "ai"),
        new(3, "Projects Server",
            "A web-based management system where Informatics 3 student teams share a dashboard, FTP file uploads, a blog, a forum, a code repository view and backups in one place.",
            "https://www.bluehost.com/blog/wp-content/uploads/2025/12/What-is-FTP.png",
            new[] { "Node.js", "Express", "React 18", "Vite", "Tailwind CSS", "REST API" },
            "https://github.com/tiller26/Projects-Server.git", "iot"),
        new(4, "Delivery Route Optimisation Agent",
            "A system that plans delivery routes for a fleet of vehicles so each customer is served within their time window, using a genetic algorithm split into several \"islands\" that evolve separately and swap their best routes.",
            "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQZg4A9UDyCEc3InZTRbiqmCkqNc3yXpbJAVY68uMl_98npLwhiMyG86w0&s=10",
            new[] { "Python", "Genetic Algorithms", "Optimization", "Data Visualization" },
            "https://github.com/tiller26/Delivery-Route-Optimisation-Agent.git", "ai"),
        new(5, "Nocturnal Eye",
            "A project that improves the detection and tracking of livestock and wildlife in low light areas.",
            "https://oem.flir.com/globalassets/news/news-center/camera-cores--components/large-animal-detection_boxes_1200x628.jpg",
            new[] { "Python", "PyTorch", "TorchVision", "Ultralytics YOLOv8", "DeepSORT", "OpenCV", "NumPy", "SciPy", "Matplotlib", "PyQt5", "CUDA", "PyInstaller" },
            "https://github.com/tiller26/Nocturnal-Eye-.git", "ai"),
        new(6, "Generative Modelling for Anomaly detection",
            "A system to detect and locate defects in product images using AI-based image reconstruction.",
            "https://media.springernature.com/lw685/springer-static/image/art%3A10.1038%2Fs41467-025-56321-y/MediaObjects/41467_2025_56321_Fig2_HTML.png",
            new[] { "Python", "PyTorch", "NumPy", "PyQt5", "Neural Networks" },
            "https://github.com/tiller26/Generative-Modelling-for-Anomaly-Detection.git", "ai"),
        new(7, "Artis at Auction",
            "An e-commerce website that sells art through an action",
            "https://www.aber.ac.uk/en/lifelong-learning/art-design/image-menu/file---2024-07-17T125953.328.jpg",
            new[] { ".Net", "C#", "SQL-Server", "E-commerce" },
            "https://github.com/tiller26/Artis-At-Auction.git", "web"),
        
    };

    public static readonly (string Id, string Name)[] ProjectCategories =
    {
        ("all", "All Projects"),
        ("web", "Web Development"),
        ("ai", "AI & ML"),
        ("iot", "IoT"),
    };

    public static string CategoryIcon(string category) => category switch
    {
        "ai" => "bot",
        "web" => "monitor-smartphone",
        "iot" => "cpu",
        "ml" => "brain",
        "data" => "bar-chart",
        _ => "code",
    };

    public static string CategoryName(string category) => category switch
    {
        "iot" => "IoT",
        "ai" => "AI & ML",
        _ => category,
    };

    // ---------------------------------------------------------------- Resume
    public static readonly ResumeHighlight[] ResumeHighlights =
    {
        new("AI & ML Specialist",
            "Specializing in machine learning algorithms and AI applications with practical implementation",
            "brain"),
        new("Full-Stack Developer",
            "Proficient in both front-end and back-end technologies, creating complete web solutions",
            "code"),
        new("Web Developer",
            "Experienced in building web applications using react framework and plain HTML and CSS",
            "cpu"),
        new("Data Scientist",
            "Skilled in statistical modelling, machine learning, and turning complex data into predictions and decisions",
            "brain"),
    };

    public static readonly SoftSkill[] SoftSkills =
    {
        new("Problem Solving", "Analytical approach to complex technical challenges"),
        new("Communication", "Clear technical and non-technical communication"),
        new("Team Collaboration", "Effective work in cross-functional teams"),
        new("Adaptability", "Quick learning of new technologies and methodologies"),
        new("Time Management", "Efficient project delivery within deadlines"),
        new("Critical Thinking", "Analytical evaluation of solutions and approaches"),
    };

    public static readonly ResumeEducation[] ResumeEducationEntries =
    {
        new("University of Johannesburg", "Bachelor of Scinece in IT (BSc)",
            "Computer Science & Informatics ", "2023 - 2025", "66%", "Johannesburg , South Africa",
            new[]
            {
                "Object Oriented Programming", "Data Structures & Algorithms",
                "Data Communication","Operating Systems","Database Design", "Web Development",
                "Software Engineering",
            }),
        new("MES Kishora Kendra, Bengaluru", "Pre-University College",
            "Science Stream", "2019 - 2021", "85%", "Bengaluru, India",
            new[] { "Physics", "Chemistry", "Mathematics", "Computer Science" }),
    };

    public static readonly Experience[] ExperienceEntries =
    {
        new("Freelance Developer", "Self-employed", "January 2023 - Present",
            "Working as a freelance developer on various projects, specializing in web development and AI solutions.",
            new[]
            {
                "Developed full-stack web applications for clients using React, Node.js, and MongoDB",
                "Created AI-powered solutions for data analysis and automation",
                "Managed project timelines and client communication",
                "Integrated AI tools into development workflows for improved efficiency",
            }),
        new("Web Developer Intern", "SkillCraft Technologies", "November 2024 - December 2024",
            "Developed and maintained web applications using React.js and Node.js. Collaborated with senior developers to implement new features and fix bugs.",
            new[]
            {
                "Developed responsive front-end interfaces using React.js",
                "Implemented RESTful APIs using Node.js and Express",
                "Participated in code reviews and team meetings",
                "Optimized applications for maximum speed and scalability",
            }),
        new("Open Source Contributor", "GitHub Community", "January 2022 - Present",
            "Actively contributed to various open-source projects, focusing on web development and machine learning libraries.",
            new[]
            {
                "Fixed bugs and implemented new features in popular repositories",
                "Collaborated with developers worldwide through pull requests",
                "Improved documentation for better user experience",
                "Participated in code reviews and discussions",
            }),
    };

    public static readonly ResumeProject[] ResumeProjects =
    {
        new("Income Tax Fraud Detection",
            "Developed an AI-powered system to detect fraudulent activities in income tax filings using machine learning algorithms and data pattern analysis.",
            new[] { "Python", "Machine Learning", "AI", "Data Analysis", "TensorFlow" },
            "03/2023 - 04/2023", "Open-source",
            new[]
            {
                "Created custom algorithms to identify suspicious patterns in tax filings",
                "Implemented a dashboard to visualize fraud detection metrics",
                "Achieved 92% accuracy in identifying fraudulent transactions",
            }),
        new("Oral Cancer Detection",
            "Built a deep learning model to detect and classify oral cancer stages from medical images, helping in early diagnosis and treatment planning.",
            new[] { "Python", "TensorFlow", "Neural Networks", "Computer Vision", "OpenCV" },
            "05/2023 - 08/2023", "2nd Year Project",
            new[]
            {
                "Conducted data collection and preprocessing for oral cancer detection",
                "Designed and implemented a machine learning model for image classification using CNNs",
                "Achieved 89% accuracy in detecting early-stage oral cancer",
            }),
        new("Object Tracking using OpenCV",
            "Developed an object detection and tracking system using OpenCV and KCF Tracker that can identify and follow objects in video streams.",
            new[] { "Python", "OpenCV", "Computer Vision", "AI" },
            "03/2023 - 04/2023", "Open-source",
            new[]
            {
                "Developed an open-source AI project for object detection using encoded data",
                "Utilized compatible video sources to recognize objects seen through a camera",
                "Implemented real-time tracking with minimal latency",
            }),
        new("Credit Card Fraud Detection",
            "Created a machine learning model to analyze whether credit card transactions are fraudulent by identifying unusual patterns and anomalies.",
            new[] { "Python", "Machine Learning", "Data Science", "Statistical Analysis" },
            "01/2023 - 03/2023", "Personal Project",
            new[]
            {
                "Trained models on large datasets of transaction data",
                "Implemented feature engineering to improve detection accuracy",
                "Developed a real-time alert system for suspicious transactions",
            }),
        new("Contextualized Topic Modeling",
            "Built a Python package to run contextualized topic modeling with BERT embeddings, enabling more accurate text analysis and categorization.",
            new[] { "Python", "NLP", "BERT", "Machine Learning" },
            "11/2022 - 01/2023", "Research Project",
            new[]
            {
                "Created a reusable library for topic modeling tasks",
                "Implemented BERT embeddings for improved contextual understanding",
                "Published package with documentation for community use",
            }),
    };

    public static readonly ResumeCertification[] ResumeCertifications =
    {
        new("API Prototyping Learning Path", "Postman", "December 2024",
            "API Prototyping, API Testing, API Documentation", "PST-APL-2024"),
        new("Career Essentials in Generative AI", "Microsoft and LinkedIn", "November 2024",
            "Generative AI, Prompt Engineering, LLM Applications", "MSLI-GAI-2024"),
        new("Learning Microsoft Power BI", "Infosys Springboard", "November 2024",
            "Microsoft Power BI, Data Visualization, Business Intelligence", "ISB-PBI-2024"),
        new("Neural Networks and Deep Learning", "Great Learning", "January 2024",
            "Neural Networks, Deep Learning, AI Architecture", "GL-NNDL-2024"),
        new("Real Life Machine Learning and Data Science Projects", "Udemy", "November 2022",
            "Machine Learning, Data Science, Practical Implementation", "UC-e1c70903-b810-4b6b-8749-eebd3345715"),
    };

    public static readonly TechnicalSkill[] TechnicalSkills =
    {
        new("JavaScript", "Frontend", "#F7DF1E", "rgba(234,179,8,.2)", "devicon-javascript-plain"),
        new("Python", "AI/ML", "#3776AB", "rgba(59,130,246,.2)", "devicon-python-plain"),
        new("R-Programming", "AI/ML", "#276DC3", "rgba(37,99,235,.2)", "devicon-r-original"),
        new("NextJS", "Frontend", "#000000", "rgba(17,24,39,.2)", "devicon-nextjs-original"),
        new("ReactJs", "Frontend", "#61DAFB", "rgba(6,182,212,.2)", "devicon-react-original"),
        new("HTML", "Frontend", "#E34F26", "rgba(239,68,68,.2)", "devicon-html5-plain"),
        new("CSS", "Frontend", "#1572B6", "rgba(37,99,235,.2)", "devicon-css3-plain"),
        new("BootStrap", "Frontend", "#7952B3", "rgba(147,51,234,.2)", "devicon-bootstrap-plain"),
        new("Tailwind", "Frontend", "#06B6D4", "rgba(6,182,212,.2)", "devicon-tailwindcss-plain"),
        new("Node.JS", "Backend", "#339933", "rgba(22,163,74,.2)", "devicon-nodejs-plain"),
        new("Express.JS", "Backend", "#000000", "rgba(127,29,29,.2)", "devicon-express-original"),
        new("MongoDB", "Database", "#47A248", "rgba(34,197,94,.2)", "devicon-mongodb-plain"),
        new("MySQL", "Database", "#4479A1", "rgba(59,130,246,.2)", "devicon-mysql-plain"),
        new("GitHub", "Tool", "#181717", "rgba(17,24,39,.2)", "devicon-github-original"),
        new("VSCode", "Tool", "#181717", "rgba(30,58,138,.2)", "devicon-vscode-original"),
        new("Git", "Tool", "#F05032", "rgba(239,68,68,.2)", "devicon-git-plain"),
        new("Pandas", "AI/ML", "#150458", "rgba(49,46,129,.2)", "devicon-pandas-original"),
        new("Numpy", "AI/ML", "#013243", "rgba(88,28,135,.2)", "devicon-numpy-original"),
        new("Matplotlib", "AI/ML", "#11557C", "rgba(29,78,216,.2)", "devicon-matplotlib-plain"),
        new("OpenCV", "AI/ML", "#5C3EE8", "rgba(147,51,234,.2)", "devicon-opencv-plain"),
        new("Tensorflow", "AI/ML", "#FF6F00", "rgba(234,88,12,.2)", "devicon-tensorflow-original"),
        new("Vue.JS", "Frontend", "#F24E1E", "rgba(49,46,129,.2)", "devicon-vuejs-plain"),
        new("Firebase", "Database", "#F24E1E", "rgba(239,68,68,.2)", "devicon-firebase-plain"),
    };

    // (label, data-filter value) — matches the original filter buttons.
    public static readonly (string Label, string Filter)[] SkillFilters =
    {
        ("All", "All"),
        ("Frontend", "Frontend"),
        ("AI/ML", "AI/ML"),
        ("Backend", "Backend"),
        ("Databases", "Database"),
        ("Tools", "Tool"),
    };
}
