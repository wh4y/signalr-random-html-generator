using System.Text;

namespace SimpleSignalRServer.Services
{
    public static class HtmlContentGenerator
    {
        private static readonly Random _random = new Random();
        private static readonly string[] _colors = { "#FF6B6B", "#4ECDC4", "#45B7D1", "#96CEB4", "#FFEAA7", "#DDA0DD", "#98D8C8", "#F7DC6F" };
        private static readonly string[] _names = { "Alice", "Bob", "Charlie", "Diana", "Eve", "Frank", "Grace", "Henry", "Ivy", "Jack" };
        private static readonly string[] _statuses = { "Active", "Inactive", "Pending", "Completed", "In Progress", "Cancelled", "Approved", "Rejected" };
        private static readonly string[] _departments = { "Engineering", "Marketing", "Sales", "HR", "Finance", "Operations", "Support", "Design" };
        private static readonly string[] _programmingLanguages = { "C#", "JavaScript", "Python", "Java", "TypeScript", "Go", "Rust", "PHP" };
        private static readonly string[] _frameworks = { "ASP.NET Core", "React", "Angular", "Vue.js", "Django", "Spring Boot", "Express.js", "Laravel" };
        private static readonly string[] _topics = { "Authentication", "Database Design", "API Development", "Frontend Architecture", "DevOps", "Security", "Performance", "Testing" };

        public static string GenerateRandomHtml()
        {
            var html = new StringBuilder();
            var componentType = _random.Next(1, 11); // Expanded range for new content types

            switch (componentType)
            {
                case 1:
                    html.Append(GenerateUserCard());
                    break;
                case 2:
                    html.Append(GenerateProgressBar());
                    break;
                case 3:
                    html.Append(GenerateAlert());
                    break;
                case 4:
                    html.Append(GenerateDataTable());
                    break;
                case 5:
                    html.Append(GenerateMetricCard());
                    break;
                case 6:
                    html.Append(GenerateCodeExample());
                    break;
                case 7:
                    html.Append(GenerateTutorialSection());
                    break;
                case 8:
                    html.Append(GenerateDocumentationArticle());
                    break;
                case 9:
                    html.Append(GenerateTechnicalBlog());
                    break;
                case 10:
                    html.Append(GenerateAPIReference());
                    break;
            }

            return html.ToString();
        }

        private static string GenerateUserCard()
        {
            var name = _names[_random.Next(_names.Length)];
            var userId = _random.Next(1000, 9999);
            var department = _departments[_random.Next(_departments.Length)];
            var status = _statuses[_random.Next(_statuses.Length)];
            var color = _colors[_random.Next(_colors.Length)];

            return $@"
                <div style='border: 2px solid {color}; border-radius: 8px; padding: 16px; margin: 8px; background: linear-gradient(135deg, {color}20, {color}10); font-family: Arial, sans-serif;'>
                    <h3 style='margin: 0 0 8px 0; color: {color};'>👤 User Profile</h3>
                    <p><strong>Name:</strong> {name}</p>
                    <p><strong>ID:</strong> #{userId}</p>
                    <p><strong>Department:</strong> {department}</p>
                    <p><strong>Status:</strong> <span style='background: {color}; color: white; padding: 2px 8px; border-radius: 12px; font-size: 12px;'>{status}</span></p>
                    <p><strong>Last Updated:</strong> {DateTime.Now:HH:mm:ss}</p>
                </div>";
        }

        private static string GenerateProgressBar()
        {
            var progress = _random.Next(0, 101);
            var taskName = $"Task #{_random.Next(100, 999)}";
            var color = _colors[_random.Next(_colors.Length)];

            return $@"
                <div style='border: 1px solid #ddd; border-radius: 8px; padding: 16px; margin: 8px; background: white; font-family: Arial, sans-serif;'>
                    <h4 style='margin: 0 0 12px 0; color: #333;'>📊 {taskName}</h4>
                    <div style='background: #f0f0f0; border-radius: 10px; overflow: hidden; height: 20px;'>
                        <div style='background: {color}; height: 100%; width: {progress}%; transition: width 0.3s ease;'></div>
                    </div>
                    <p style='margin: 8px 0 0 0; text-align: center; font-weight: bold; color: {color};'>{progress}% Complete</p>
                    <p style='margin: 4px 0 0 0; text-align: center; font-size: 12px; color: #666;'>Updated: {DateTime.Now:HH:mm:ss}</p>
                </div>";
        }

        private static string GenerateAlert()
        {
            var alertTypes = new[] { 
                ("🚨", "Error", "#FF6B6B", "System malfunction detected"),
                ("⚠️", "Warning", "#FFEAA7", "Resource usage high"),
                ("ℹ️", "Info", "#45B7D1", "New update available"),
                ("✅", "Success", "#96CEB4", "Operation completed successfully")
            };

            var alert = alertTypes[_random.Next(alertTypes.Length)];
            var alertId = _random.Next(1000, 9999);

            return $@"
                <div style='border-left: 4px solid {alert.Item3}; background: {alert.Item3}20; padding: 12px 16px; margin: 8px; border-radius: 0 4px 4px 0; font-family: Arial, sans-serif;'>
                    <div style='display: flex; align-items: center; margin-bottom: 8px;'>
                        <span style='font-size: 18px; margin-right: 8px;'>{alert.Item1}</span>
                        <strong style='color: {alert.Item3}; margin-right: 8px;'>{alert.Item2}</strong>
                        <span style='color: #666; font-size: 12px;'>#{alertId}</span>
                    </div>
                    <p style='margin: 0; color: #333;'>{alert.Item4}</p>
                    <p style='margin: 4px 0 0 0; font-size: 11px; color: #888;'>Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}</p>
                </div>";
        }

        private static string GenerateDataTable()
        {
            var rowCount = _random.Next(2, 5);
            var color = _colors[_random.Next(_colors.Length)];
            
            var html = new StringBuilder();
            html.Append($@"
                <div style='border: 1px solid #ddd; border-radius: 8px; margin: 8px; background: white; font-family: Arial, sans-serif; overflow: hidden;'>
                    <div style='background: {color}; color: white; padding: 12px; font-weight: bold;'>
                        📋 Data Report - {DateTime.Now:HH:mm:ss}
                    </div>
                    <table style='width: 100%; border-collapse: collapse;'>
                        <thead>
                            <tr style='background: #f8f9fa;'>
                                <th style='padding: 8px; border-bottom: 1px solid #ddd; text-align: left;'>ID</th>
                                <th style='padding: 8px; border-bottom: 1px solid #ddd; text-align: left;'>Name</th>
                                <th style='padding: 8px; border-bottom: 1px solid #ddd; text-align: left;'>Value</th>
                                <th style='padding: 8px; border-bottom: 1px solid #ddd; text-align: left;'>Status</th>
                            </tr>
                        </thead>
                        <tbody>");

            for (int i = 0; i < rowCount; i++)
            {
                var id = _random.Next(1000, 9999);
                var name = _names[_random.Next(_names.Length)];
                var value = _random.Next(100, 9999);
                var status = _statuses[_random.Next(_statuses.Length)];
                var rowColor = i % 2 == 0 ? "#ffffff" : "#f8f9fa";

                html.Append($@"
                            <tr style='background: {rowColor};'>
                                <td style='padding: 8px; border-bottom: 1px solid #eee;'>{id}</td>
                                <td style='padding: 8px; border-bottom: 1px solid #eee;'>{name}</td>
                                <td style='padding: 8px; border-bottom: 1px solid #eee; font-weight: bold;'>${value}</td>
                                <td style='padding: 8px; border-bottom: 1px solid #eee;'>
                                    <span style='background: {color}40; color: {color}; padding: 2px 6px; border-radius: 8px; font-size: 11px;'>{status}</span>
                                </td>
                            </tr>");
            }

            html.Append(@"
                        </tbody>
                    </table>
                </div>");

            return html.ToString();
        }

        private static string GenerateMetricCard()
        {
            var metrics = new[] { 
                ("👥", "Active Users", _random.Next(1000, 9999).ToString()),
                ("💰", "Revenue", $"${_random.Next(10000, 99999):N0}"),
                ("📈", "Growth Rate", $"{_random.Next(1, 25)}%"),
                ("⚡", "Performance", $"{_random.Next(85, 99)}%"),
                ("🔄", "Uptime", $"{_random.Next(95, 100)}.{_random.Next(0, 99):D2}%")
            };

            var metric = metrics[_random.Next(metrics.Length)];
            var color = _colors[_random.Next(_colors.Length)];
            var change = _random.Next(-15, 25);
            var changeColor = change >= 0 ? "#96CEB4" : "#FF6B6B";
            var changeIcon = change >= 0 ? "↗️" : "↘️";

            return $@"
                <div style='border: 1px solid {color}40; border-radius: 12px; padding: 20px; margin: 8px; background: linear-gradient(135deg, {color}10, white); font-family: Arial, sans-serif; text-align: center;'>
                    <div style='font-size: 24px; margin-bottom: 8px;'>{metric.Item1}</div>
                    <h3 style='margin: 0 0 4px 0; color: #333; font-size: 14px;'>{metric.Item2}</h3>
                    <div style='font-size: 28px; font-weight: bold; color: {color}; margin: 8px 0;'>{metric.Item3}</div>
                    <div style='font-size: 12px; color: {changeColor};'>
                        {changeIcon} {Math.Abs(change)}% from last hour
                    </div>
                    <div style='font-size: 10px; color: #888; margin-top: 8px;'>
                        Last updated: {DateTime.Now:HH:mm:ss}
                    </div>
                </div>";
        }

        private static string GenerateCodeExample()
        {
            var language = _programmingLanguages[_random.Next(_programmingLanguages.Length)];
            var color = _colors[_random.Next(_colors.Length)];
            var codeExamples = GetCodeExampleForLanguage(language);
            var example = codeExamples[_random.Next(codeExamples.Length)];

            return $@"
                <div style='border: 1px solid {color}; border-radius: 12px; padding: 20px; margin: 8px; background: linear-gradient(135deg, {color}05, white); font-family: Arial, sans-serif;'>
                    <div style='display: flex; align-items: center; margin-bottom: 16px;'>
                        <span style='font-size: 20px; margin-right: 8px;'>💻</span>
                        <h3 style='margin: 0; color: {color};'>{language} Code Example</h3>
                        <span style='margin-left: auto; background: {color}20; color: {color}; padding: 4px 8px; border-radius: 12px; font-size: 12px; font-weight: bold;'>LIVE</span>
                    </div>
                    
                    <div style='background: #1e1e1e; border-radius: 8px; padding: 16px; margin: 12px 0; overflow-x: auto;'>
                        <pre style='margin: 0; color: #d4d4d4; font-family: ""Consolas"", ""Monaco"", monospace; font-size: 14px; line-height: 1.4;'>{example.code}</pre>
                    </div>
                    
                    <div style='background: {color}10; border-radius: 8px; padding: 12px; margin: 12px 0;'>
                        <h4 style='margin: 0 0 8px 0; color: {color}; font-size: 14px;'>📝 Explanation:</h4>
                        <p style='margin: 0; color: #333; font-size: 13px; line-height: 1.5;'>{example.explanation}</p>
                    </div>
                    
                    <div style='display: flex; justify-content: space-between; align-items: center; margin-top: 16px; font-size: 12px; color: #666;'>
                        <span>⭐ Difficulty: {example.difficulty}</span>
                        <span>🕒 Updated: {DateTime.Now:HH:mm:ss}</span>
                    </div>
                </div>";
        }

        private static string GenerateTutorialSection()
        {
            var topic = _topics[_random.Next(_topics.Length)];
            var framework = _frameworks[_random.Next(_frameworks.Length)];
            var color = _colors[_random.Next(_colors.Length)];
            var stepCount = _random.Next(3, 6);

            var html = new StringBuilder();
            html.Append($@"
                <div style='border: 2px solid {color}; border-radius: 12px; padding: 24px; margin: 8px; background: white; font-family: Arial, sans-serif;'>
                    <div style='text-align: center; margin-bottom: 20px;'>
                        <span style='font-size: 32px;'>🎓</span>
                        <h2 style='margin: 8px 0; color: {color}; font-size: 24px;'>{topic} Tutorial</h2>
                        <p style='margin: 0; color: #666; font-size: 16px;'>Learn {topic} with {framework}</p>
                    </div>
                    
                    <div style='background: {color}10; border-radius: 8px; padding: 16px; margin: 16px 0;'>
                        <h3 style='margin: 0 0 12px 0; color: {color}; font-size: 18px;'>🎯 What You'll Learn</h3>
                        <ul style='margin: 0; padding-left: 20px; color: #333;'>
                            <li>Core concepts of {topic.ToLower()}</li>
                            <li>Best practices and common patterns</li>
                            <li>Real-world implementation examples</li>
                            <li>Performance optimization techniques</li>
                            <li>Security considerations and guidelines</li>
                        </ul>
                    </div>");

            html.Append($@"
                    <div style='margin: 20px 0;'>
                        <h3 style='color: {color}; margin-bottom: 16px; font-size: 18px;'>📋 Tutorial Steps</h3>");

            for (int i = 1; i <= stepCount; i++)
            {
                var stepTitle = GetTutorialStepTitle(topic, i);
                var isCompleted = i <= _random.Next(1, stepCount + 1);
                var stepColor = isCompleted ? "#96CEB4" : "#ddd";
                var stepIcon = isCompleted ? "✅" : "⏳";

                html.Append($@"
                        <div style='display: flex; align-items: center; padding: 12px; margin: 8px 0; background: {stepColor}20; border-left: 4px solid {stepColor}; border-radius: 0 8px 8px 0;'>
                            <span style='font-size: 18px; margin-right: 12px;'>{stepIcon}</span>
                            <div>
                                <h4 style='margin: 0; color: #333; font-size: 14px;'>Step {i}: {stepTitle}</h4>
                                <p style='margin: 4px 0 0 0; font-size: 12px; color: #666;'>Estimated time: {_random.Next(5, 30)} minutes</p>
                            </div>
                        </div>");
            }

            html.Append($@"
                    </div>
                    
                    <div style='background: linear-gradient(135deg, {color}20, {color}10); border-radius: 8px; padding: 16px; margin: 16px 0; text-align: center;'>
                        <h4 style='margin: 0 0 8px 0; color: {color};'>💡 Pro Tip</h4>
                        <p style='margin: 0; color: #333; font-style: italic;'>""Always test your {topic.ToLower()} implementation in a development environment before deploying to production.""</p>
                    </div>
                    
                    <div style='display: flex; justify-content: space-between; align-items: center; margin-top: 20px; padding-top: 16px; border-top: 1px solid #eee;'>
                        <div style='font-size: 12px; color: #666;'>
                            <span>📚 Tutorial ID: #{_random.Next(1000, 9999)}</span>
                        </div>
                        <div style='font-size: 12px; color: #666;'>
                            <span>🕒 Last updated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}</span>
                        </div>
                    </div>
                </div>");

            return html.ToString();
        }

        private static string GenerateDocumentationArticle()
        {
            var topic = _topics[_random.Next(_topics.Length)];
            var color = _colors[_random.Next(_colors.Length)];
            var readTime = _random.Next(3, 15);

            return $@"
                <div style='border: 1px solid #e0e0e0; border-radius: 12px; padding: 24px; margin: 8px; background: white; font-family: Arial, sans-serif; max-width: 800px;'>
                    <header style='text-align: center; margin-bottom: 24px; padding-bottom: 16px; border-bottom: 2px solid {color};'>
                        <span style='font-size: 36px;'>📖</span>
                        <h1 style='margin: 12px 0 8px 0; color: {color}; font-size: 28px;'>Complete Guide to {topic}</h1>
                        <div style='display: flex; justify-content: center; gap: 16px; margin-top: 12px; font-size: 14px; color: #666;'>
                            <span>📅 {DateTime.Now:MMM dd, yyyy}</span>
                            <span>⏱️ {readTime} min read</span>
                            <span>👁️ {_random.Next(100, 9999)} views</span>
                        </div>
                    </header>
                    
                    <div style='margin: 20px 0;'>
                        <h2 style='color: {color}; font-size: 20px; margin-bottom: 12px;'>🚀 Introduction</h2>
                        <p style='color: #333; line-height: 1.6; margin-bottom: 16px;'>
                            {topic} is a critical aspect of modern software development that enables teams to build robust, scalable, and maintainable applications. 
                            In this comprehensive guide, we'll explore the fundamental concepts, best practices, and advanced techniques that will help you master {topic.ToLower()}.
                        </p>
                        <p style='color: #333; line-height: 1.6; margin-bottom: 16px;'>
                            Whether you're a beginner looking to understand the basics or an experienced developer seeking to refine your skills, 
                            this article provides practical insights and real-world examples that you can apply immediately in your projects.
                        </p>
                    </div>
                    
                    <div style='background: {color}10; border-left: 4px solid {color}; padding: 16px; margin: 20px 0; border-radius: 0 8px 8px 0;'>
                        <h3 style='margin: 0 0 12px 0; color: {color}; font-size: 16px;'>📋 Table of Contents</h3>
                        <ul style='margin: 0; padding-left: 20px; color: #333;'>
                            <li>Understanding {topic} Fundamentals</li>
                            <li>Setting Up Your Development Environment</li>
                            <li>Core Concepts and Terminology</li>
                            <li>Implementation Strategies</li>
                            <li>Common Pitfalls and How to Avoid Them</li>
                            <li>Advanced Techniques and Optimization</li>
                            <li>Testing and Debugging</li>
                            <li>Production Deployment Considerations</li>
                        </ul>
                    </div>
                    
                    <div style='margin: 24px 0;'>
                        <h2 style='color: {color}; font-size: 20px; margin-bottom: 12px;'>🔧 Key Concepts</h2>
                        <div style='display: grid; grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); gap: 12px; margin: 16px 0;'>
                            <div style='background: #f8f9fa; border: 1px solid #e9ecef; border-radius: 8px; padding: 12px; text-align: center;'>
                                <div style='font-size: 20px; margin-bottom: 8px;'>⚡</div>
                                <h4 style='margin: 0; color: #333; font-size: 14px;'>Performance</h4>
                            </div>
                            <div style='background: #f8f9fa; border: 1px solid #e9ecef; border-radius: 8px; padding: 12px; text-align: center;'>
                                <div style='font-size: 20px; margin-bottom: 8px;'>🔒</div>
                                <h4 style='margin: 0; color: #333; font-size: 14px;'>Security</h4>
                            </div>
                            <div style='background: #f8f9fa; border: 1px solid #e9ecef; border-radius: 8px; padding: 12px; text-align: center;'>
                                <div style='font-size: 20px; margin-bottom: 8px;'>📈</div>
                                <h4 style='margin: 0; color: #333; font-size: 14px;'>Scalability</h4>
                            </div>
                            <div style='background: #f8f9fa; border: 1px solid #e9ecef; border-radius: 8px; padding: 12px; text-align: center;'>
                                <div style='font-size: 20px; margin-bottom: 8px;'>🛠️</div>
                                <h4 style='margin: 0; color: #333; font-size: 14px;'>Maintainability</h4>
                            </div>
                        </div>
                    </div>
                    
                    <div style='background: linear-gradient(135deg, {color}15, {color}05); border-radius: 8px; padding: 20px; margin: 24px 0;'>
                        <h3 style='margin: 0 0 12px 0; color: {color}; font-size: 18px;'>💡 Expert Insight</h3>
                        <blockquote style='margin: 0; padding: 0; font-style: italic; color: #333; border-left: 3px solid {color}; padding-left: 16px;'>
                            ""The key to successful {topic.ToLower()} implementation lies in understanding your specific use case and choosing the right tools and patterns that align with your project's requirements and constraints.""
                        </blockquote>
                        <p style='margin: 12px 0 0 0; font-size: 12px; color: #666; text-align: right;'>- Senior Software Architect</p>
                    </div>
                    
                    <footer style='margin-top: 24px; padding-top: 16px; border-top: 1px solid #eee; display: flex; justify-content: space-between; align-items: center;'>
                        <div style='font-size: 12px; color: #666;'>
                            <span>📝 Article #{_random.Next(1000, 9999)}</span>
                        </div>
                        <div style='display: flex; gap: 8px;'>
                            <span style='background: {color}20; color: {color}; padding: 4px 8px; border-radius: 12px; font-size: 11px;'>{topic}</span>
                            <span style='background: #f0f0f0; color: #666; padding: 4px 8px; border-radius: 12px; font-size: 11px;'>Documentation</span>
                        </div>
                    </footer>
                </div>";
        }

        private static string GenerateTechnicalBlog()
        {
            var language = _programmingLanguages[_random.Next(_programmingLanguages.Length)];
            var framework = _frameworks[_random.Next(_frameworks.Length)];
            var color = _colors[_random.Next(_colors.Length)];
            var author = _names[_random.Next(_names.Length)];

            return $@"
                <article style='border: 1px solid #e0e0e0; border-radius: 12px; padding: 24px; margin: 8px; background: white; font-family: Arial, sans-serif; max-width: 900px;'>
                    <header style='margin-bottom: 24px;'>
                        <div style='display: flex; align-items: center; margin-bottom: 16px;'>
                            <span style='font-size: 32px; margin-right: 12px;'>✍️</span>
                            <div>
                                <h1 style='margin: 0; color: {color}; font-size: 26px;'>Building Modern Apps with {language} and {framework}</h1>
                                <p style='margin: 4px 0 0 0; color: #666; font-size: 16px;'>A deep dive into modern development practices</p>
                            </div>
                        </div>
                        
                        <div style='display: flex; align-items: center; gap: 16px; padding: 12px; background: #f8f9fa; border-radius: 8px;'>
                            <div style='width: 40px; height: 40px; border-radius: 50%; background: {color}; display: flex; align-items: center; justify-content: center; color: white; font-weight: bold;'>
                                {author.Substring(0, 1)}
                            </div>
                            <div>
                                <p style='margin: 0; font-weight: bold; color: #333;'>{author}</p>
                                <p style='margin: 0; font-size: 12px; color: #666;'>Senior Developer • {DateTime.Now:MMM dd, yyyy}</p>
                            </div>
                            <div style='margin-left: auto; text-align: right; font-size: 12px; color: #666;'>
                                <p style='margin: 0;'>⏱️ 8 min read</p>
                                <p style='margin: 0;'>👍 {_random.Next(50, 500)} likes</p>
                            </div>
                        </div>
                    </header>
                    
                    <section style='margin: 24px 0;'>
                        <h2 style='color: {color}; font-size: 20px; margin-bottom: 16px;'>🎯 The Challenge</h2>
                        <p style='color: #333; line-height: 1.6; margin-bottom: 16px;'>
                            In today's fast-paced development environment, choosing the right technology stack is crucial for project success. 
                            {language} combined with {framework} offers a powerful combination that addresses many common development challenges.
                        </p>
                        <p style='color: #333; line-height: 1.6; margin-bottom: 16px;'>
                            This article explores practical strategies for leveraging these technologies to build scalable, maintainable applications 
                            that can adapt to changing business requirements while maintaining high performance standards.
                        </p>
                    </section>
                    
                    <section style='background: {color}08; border-radius: 8px; padding: 20px; margin: 24px 0;'>
                        <h3 style='margin: 0 0 16px 0; color: {color}; font-size: 18px;'>🔍 Key Insights</h3>
                        <div style='display: grid; gap: 12px;'>
                            <div style='display: flex; align-items: start; gap: 12px;'>
                                <span style='background: {color}; color: white; border-radius: 50%; width: 24px; height: 24px; display: flex; align-items: center; justify-content: center; font-size: 12px; font-weight: bold; flex-shrink: 0;'>1</span>
                                <p style='margin: 0; color: #333;'><strong>Architecture Patterns:</strong> Implementing clean architecture principles ensures long-term maintainability and testability.</p>
                            </div>
                            <div style='display: flex; align-items: start; gap: 12px;'>
                                <span style='background: {color}; color: white; border-radius: 50%; width: 24px; height: 24px; display: flex; align-items: center; justify-content: center; font-size: 12px; font-weight: bold; flex-shrink: 0;'>2</span>
                                <p style='margin: 0; color: #333;'><strong>Performance Optimization:</strong> Strategic caching and lazy loading can significantly improve user experience.</p>
                            </div>
                            <div style='display: flex; align-items: start; gap: 12px;'>
                                <span style='background: {color}; color: white; border-radius: 50%; width: 24px; height: 24px; display: flex; align-items: center; justify-content: center; font-size: 12px; font-weight: bold; flex-shrink: 0;'>3</span>
                                <p style='margin: 0; color: #333;'><strong>Security Best Practices:</strong> Implementing proper authentication and authorization from the start is essential.</p>
                            </div>
                        </div>
                    </section>
                    
                    <section style='margin: 24px 0;'>
                        <h3 style='color: {color}; font-size: 18px; margin-bottom: 16px;'>📊 Performance Metrics</h3>
                        <div style='display: grid; grid-template-columns: repeat(auto-fit, minmax(150px, 1fr)); gap: 12px;'>
                            <div style='background: #f8f9fa; border: 1px solid #e9ecef; border-radius: 8px; padding: 16px; text-align: center;'>
                                <div style='font-size: 24px; font-weight: bold; color: {color}; margin-bottom: 4px;'>{_random.Next(50, 99)}%</div>
                                <div style='font-size: 12px; color: #666;'>Performance Gain</div>
                            </div>
                            <div style='background: #f8f9fa; border: 1px solid #e9ecef; border-radius: 8px; padding: 16px; text-align: center;'>
                                <div style='font-size: 24px; font-weight: bold; color: {color}; margin-bottom: 4px;'>{_random.Next(200, 800)}ms</div>
                                <div style='font-size: 12px; color: #666;'>Load Time</div>
                            </div>
                            <div style='background: #f8f9fa; border: 1px solid #e9ecef; border-radius: 8px; padding: 16px; text-align: center;'>
                                <div style='font-size: 24px; font-weight: bold; color: {color}; margin-bottom: 4px;'>{_random.Next(85, 98)}</div>
                                <div style='font-size: 12px; color: #666;'>Lighthouse Score</div>
                            </div>
                        </div>
                    </section>
                    
                    <section style='background: linear-gradient(135deg, {color}10, white); border: 1px solid {color}30; border-radius: 8px; padding: 20px; margin: 24px 0;'>
                        <h3 style='margin: 0 0 12px 0; color: {color}; font-size: 18px;'>🚀 Next Steps</h3>
                        <p style='margin: 0 0 12px 0; color: #333; line-height: 1.6;'>
                            Ready to implement these concepts in your next project? Start by setting up a basic {framework} application 
                            and gradually incorporate the patterns and practices discussed in this article.
                        </p>
                        <div style='display: flex; gap: 8px; margin-top: 16px;'>
                            <span style='background: {color}; color: white; padding: 6px 12px; border-radius: 16px; font-size: 12px; font-weight: bold;'>#{language}</span>
                            <span style='background: {color}; color: white; padding: 6px 12px; border-radius: 16px; font-size: 12px; font-weight: bold;'>#{framework.Replace(".", "").Replace(" ", "")}</span>
                            <span style='background: {color}; color: white; padding: 6px 12px; border-radius: 16px; font-size: 12px; font-weight: bold;'>#BestPractices</span>
                        </div>
                    </section>
                    
                    <footer style='margin-top: 24px; padding-top: 16px; border-top: 1px solid #eee; display: flex; justify-content: space-between; align-items: center; font-size: 12px; color: #666;'>
                        <span>📝 Published: {DateTime.Now:yyyy-MM-dd HH:mm:ss}</span>
                        <div style='display: flex; gap: 16px;'>
                            <span>💬 {_random.Next(5, 50)} comments</span>
                            <span>🔗 {_random.Next(10, 100)} shares</span>
                        </div>
                    </footer>
                </article>";
        }

        private static string GenerateAPIReference()
        {
            var color = _colors[_random.Next(_colors.Length)];
            var endpointName = $"{_names[_random.Next(_names.Length)]}API";
            var version = $"v{_random.Next(1, 4)}.{_random.Next(0, 10)}";

            return $@"
                <div style='border: 1px solid #e0e0e0; border-radius: 12px; padding: 24px; margin: 8px; background: white; font-family: Arial, sans-serif; max-width: 1000px;'>
                    <header style='text-align: center; margin-bottom: 24px; padding-bottom: 16px; border-bottom: 2px solid {color};'>
                        <span style='font-size: 36px;'>🔌</span>
                        <h1 style='margin: 12px 0 8px 0; color: {color}; font-size: 28px;'>{endpointName} Reference</h1>
                        <div style='display: flex; justify-content: center; gap: 16px; margin-top: 12px;'>
                            <span style='background: {color}; color: white; padding: 4px 12px; border-radius: 16px; font-size: 12px; font-weight: bold;'>{version}</span>
                            <span style='background: #28a745; color: white; padding: 4px 12px; border-radius: 16px; font-size: 12px; font-weight: bold;'>STABLE</span>
                        </div>
                    </header>
                    
                    <section style='margin: 24px 0;'>
                        <h2 style='color: {color}; font-size: 20px; margin-bottom: 16px;'>📋 Overview</h2>
                        <p style='color: #333; line-height: 1.6; margin-bottom: 16px;'>
                            The {endpointName} provides a comprehensive set of RESTful endpoints for managing resources in your application. 
                            This API follows industry standards and includes built-in authentication, rate limiting, and comprehensive error handling.
                        </p>
                        
                        <div style='display: grid; grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); gap: 12px; margin: 16px 0;'>
                            <div style='background: #f8f9fa; border: 1px solid #e9ecef; border-radius: 8px; padding: 16px; text-align: center;'>
                                <div style='font-size: 24px; color: {color}; margin-bottom: 8px;'>⚡</div>
                                <h4 style='margin: 0 0 4px 0; color: #333; font-size: 14px;'>Response Time</h4>
                                <p style='margin: 0; color: #666; font-size: 12px;'>< {_random.Next(50, 200)}ms avg</p>
                            </div>
                            <div style='background: #f8f9fa; border: 1px solid #e9ecef; border-radius: 8px; padding: 16px; text-align: center;'>
                                <div style='font-size: 24px; color: {color}; margin-bottom: 8px;'>🔒</div>
                                <h4 style='margin: 0 0 4px 0; color: #333; font-size: 14px;'>Security</h4>
                                <p style='margin: 0; color: #666; font-size: 12px;'>OAuth 2.0 + JWT</p>
                            </div>
                            <div style='background: #f8f9fa; border: 1px solid #e9ecef; border-radius: 8px; padding: 16px; text-align: center;'>
                                <div style='font-size: 24px; color: {color}; margin-bottom: 8px;'>📈</div>
                                <h4 style='margin: 0 0 4px 0; color: #333; font-size: 14px;'>Rate Limit</h4>
                                <p style='margin: 0; color: #666; font-size: 12px;'>{_random.Next(100, 1000)} req/min</p>
                            </div>
                            <div style='background: #f8f9fa; border: 1px solid #e9ecef; border-radius: 8px; padding: 16px; text-align: center;'>
                                <div style='font-size: 24px; color: {color}; margin-bottom: 8px;'>🌍</div>
                                <h4 style='margin: 0 0 4px 0; color: #333; font-size: 14px;'>Uptime</h4>
                                <p style='margin: 0; color: #666; font-size: 12px;'>{_random.Next(99, 100)}.{_random.Next(90, 99)}%</p>
                            </div>
                        </div>
                    </section>
                    
                    <section style='margin: 24px 0;'>
                        <h3 style='color: {color}; font-size: 18px; margin-bottom: 16px;'>🛠️ Endpoints</h3>
                        
                        <div style='border: 1px solid #e9ecef; border-radius: 8px; margin: 12px 0; overflow: hidden;'>
                            <div style='background: #28a745; color: white; padding: 12px; display: flex; align-items: center; gap: 8px;'>
                                <span style='background: rgba(255,255,255,0.2); padding: 4px 8px; border-radius: 4px; font-size: 12px; font-weight: bold;'>GET</span>
                                <code style='background: none; color: white; font-family: monospace;'>/api/{version}/users</code>
                            </div>
                            <div style='padding: 16px; background: white;'>
                                <p style='margin: 0 0 8px 0; color: #333;'><strong>Description:</strong> Retrieve a list of users with optional filtering and pagination.</p>
                                <p style='margin: 0; color: #666; font-size: 12px;'><strong>Auth Required:</strong> Yes • <strong>Rate Limited:</strong> Yes</p>
                            </div>
                        </div>
                        
                        <div style='border: 1px solid #e9ecef; border-radius: 8px; margin: 12px 0; overflow: hidden;'>
                            <div style='background: #007bff; color: white; padding: 12px; display: flex; align-items: center; gap: 8px;'>
                                <span style='background: rgba(255,255,255,0.2); padding: 4px 8px; border-radius: 4px; font-size: 12px; font-weight: bold;'>POST</span>
                                <code style='background: none; color: white; font-family: monospace;'>/api/{version}/users</code>
                            </div>
                            <div style='padding: 16px; background: white;'>
                                <p style='margin: 0 0 8px 0; color: #333;'><strong>Description:</strong> Create a new user account with validation and email verification.</p>
                                <p style='margin: 0; color: #666; font-size: 12px;'><strong>Auth Required:</strong> Admin • <strong>Rate Limited:</strong> Yes</p>
                            </div>
                        </div>
                        
                        <div style='border: 1px solid #e9ecef; border-radius: 8px; margin: 12px 0; overflow: hidden;'>
                            <div style='background: #ffc107; color: black; padding: 12px; display: flex; align-items: center; gap: 8px;'>
                                <span style='background: rgba(0,0,0,0.1); padding: 4px 8px; border-radius: 4px; font-size: 12px; font-weight: bold;'>PUT</span>
                                <code style='background: none; color: black; font-family: monospace;'>/api/{version}/users/{{id}}</code>
                            </div>
                            <div style='padding: 16px; background: white;'>
                                <p style='margin: 0 0 8px 0; color: #333;'><strong>Description:</strong> Update an existing user's information with partial update support.</p>
                                <p style='margin: 0; color: #666; font-size: 12px;'><strong>Auth Required:</strong> Owner/Admin • <strong>Rate Limited:</strong> Yes</p>
                            </div>
                        </div>
                    </section>
                    
                    <section style='background: {color}08; border-radius: 8px; padding: 20px; margin: 24px 0;'>
                        <h3 style='margin: 0 0 16px 0; color: {color}; font-size: 18px;'>📝 Example Request</h3>
                        <div style='background: #1e1e1e; border-radius: 8px; padding: 16px; margin: 12px 0; overflow-x: auto;'>
                            <pre style='margin: 0; color: #d4d4d4; font-family: ""Consolas"", ""Monaco"", monospace; font-size: 13px; line-height: 1.4;'>curl -X GET ""https://api.example.com/api/{version}/users?page=1&amp;limit=10"" \\
     -H ""Authorization: Bearer YOUR_JWT_TOKEN"" \\
     -H ""Content-Type: application/json""</pre>
                        </div>
                        
                        <h4 style='margin: 16px 0 8px 0; color: {color}; font-size: 14px;'>Response (200 OK):</h4>
                        <div style='background: #1e1e1e; border-radius: 8px; padding: 16px; margin: 8px 0; overflow-x: auto;'>
                            <pre style='margin: 0; color: #d4d4d4; font-family: ""Consolas"", ""Monaco"", monospace; font-size: 13px; line-height: 1.4;'>{{
  ""data"": [
    {{
      ""id"": {_random.Next(1, 1000)},
      ""name"": ""{_names[_random.Next(_names.Length)]}"",
      ""email"": ""user@example.com"",
      ""status"": ""active""
    }}
  ],
  ""pagination"": {{
    ""page"": 1,
    ""limit"": 10,
    ""total"": {_random.Next(50, 500)}
  }}
}}</pre>
                        </div>
                    </section>
                    
                    <footer style='margin-top: 24px; padding-top: 16px; border-top: 1px solid #eee; display: flex; justify-content: space-between; align-items: center; font-size: 12px; color: #666;'>
                        <span>📚 API Docs • Last updated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}</span>
                        <div style='display: flex; gap: 8px;'>
                            <span style='background: {color}20; color: {color}; padding: 4px 8px; border-radius: 12px; font-size: 11px;'>REST API</span>
                            <span style='background: #f0f0f0; color: #666; padding: 4px 8px; border-radius: 12px; font-size: 11px;'>{version}</span>
                        </div>
                    </footer>
                </div>";
        }

        private static (string code, string explanation, string difficulty)[] GetCodeExampleForLanguage(string language)
        {
            return language switch
            {
                "C#" => new[]
                {
                    (
                        @"public class UserService
{
    private readonly IUserRepository _repository;
    
    public UserService(IUserRepository repository)
    {
        _repository = repository;
    }
    
    public async Task&lt;User&gt; GetUserAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }
}",
                        "This example demonstrates dependency injection and async/await patterns in C#. The UserService class follows SOLID principles by depending on an abstraction (IUserRepository) rather than a concrete implementation.",
                        "Intermediate"
                    ),
                    (
                        @"public static IEnumerable&lt;int&gt; GetPrimeNumbers(int max)
{
    for (int i = 2; i &lt;= max; i++)
    {
        if (IsPrime(i))
            yield return i;
    }
}

private static bool IsPrime(int number)
{
    if (number &lt; 2) return false;
    for (int i = 2; i &lt;= Math.Sqrt(number); i++)
        if (number % i == 0) return false;
    return true;
}",
                        "This code uses C#'s yield return feature to create a memory-efficient prime number generator. The IsPrime method implements an optimized algorithm that only checks divisors up to the square root of the number.",
                        "Advanced"
                    )
                },
                "JavaScript" => new[]
                {
                    (
                        @"const fetchUserData = async (userId) =&gt; {
  try {
    const response = await fetch(`/api/users/${userId}`);
    
    if (!response.ok) {
      throw new Error(`HTTP error! status: ${response.status}`);
    }
    
    const userData = await response.json();
    return userData;
  } catch (error) {
    console.error('Failed to fetch user data:', error);
    throw error;
  }
};",
                        "This async function demonstrates modern JavaScript error handling with fetch API. It includes proper HTTP status checking and error propagation using try-catch blocks.",
                        "Beginner"
                    ),
                    (
                        @"class EventEmitter {
  constructor() {
    this.events = new Map();
  }
  
  on(event, callback) {
    if (!this.events.has(event)) {
      this.events.set(event, []);
    }
    this.events.get(event).push(callback);
  }
  
  emit(event, data) {
    const callbacks = this.events.get(event) || [];
    callbacks.forEach(callback =&gt; callback(data));
  }
}",
                        "A simple EventEmitter implementation using ES6 classes and Map data structure. This pattern is fundamental in JavaScript for creating loosely coupled, event-driven architectures.",
                        "Intermediate"
                    )
                },
                "Python" => new[]
                {
                    (
                        @"from functools import wraps
import time

def timing_decorator(func):
    &quot;&quot;&quot;Decorator to measure function execution time&quot;&quot;&quot;
    @wraps(func)
    def wrapper(*args, **kwargs):
        start_time = time.time()
        result = func(*args, **kwargs)
        end_time = time.time()
        print(f&quot;{func.__name__} took {end_time - start_time:.4f} seconds&quot;)
        return result
    return wrapper

@timing_decorator
def expensive_operation():
    time.sleep(1)
    return &quot;Operation completed&quot;",
                        "This Python decorator measures and logs the execution time of functions. It demonstrates advanced Python concepts like decorators, *args/**kwargs, and the functools.wraps utility for preserving function metadata.",
                        "Advanced"
                    ),
                    (
                        @"class DataProcessor:
    def __init__(self, data):
        self.data = data
    
    def filter_data(self, condition):
        return [item for item in self.data if condition(item)]
    
    def transform_data(self, transformer):
        return [transformer(item) for item in self.data]

# Usage example
processor = DataProcessor([1, 2, 3, 4, 5])
filtered = processor.filter_data(lambda x: x % 2 == 0)
transformed = processor.transform_data(lambda x: x ** 2)",
                        "A simple data processing class that demonstrates Python's list comprehensions and lambda functions. This pattern is commonly used for ETL operations and functional programming approaches in Python.",
                        "Beginner"
                    )
                },
                _ => new[]
                {
                    (
                        @"// Generic code example
function processData(input) {
    const result = input
        .filter(item =&gt; item.isValid)
        .map(item =&gt; item.value)
        .reduce((acc, val) =&gt; acc + val, 0);
    
    return result;
}",
                        "This example demonstrates functional programming concepts with method chaining. It filters valid items, extracts their values, and reduces them to a sum.",
                        "Intermediate"
                    )
                }
            };
        }

        private static string GetTutorialStepTitle(string topic, int step)
        {
            var stepTitles = topic switch
            {
                "Authentication" => new[] { "Set up identity provider", "Configure JWT tokens", "Implement login flow", "Add role-based access", "Secure API endpoints" },
                "Database Design" => new[] { "Design entity relationships", "Create database schema", "Set up migrations", "Implement repositories", "Optimize queries" },
                "API Development" => new[] { "Define API contracts", "Implement controllers", "Add validation", "Document endpoints", "Test API responses" },
                "Frontend Architecture" => new[] { "Set up project structure", "Configure state management", "Create reusable components", "Implement routing", "Optimize performance" },
                "DevOps" => new[] { "Set up CI/CD pipeline", "Configure containerization", "Deploy to cloud", "Monitor applications", "Implement logging" },
                "Security" => new[] { "Identify vulnerabilities", "Implement authentication", "Add input validation", "Configure HTTPS", "Set up monitoring" },
                "Performance" => new[] { "Profile application", "Optimize database queries", "Implement caching", "Minimize bundle size", "Monitor metrics" },
                "Testing" => new[] { "Write unit tests", "Create integration tests", "Set up test automation", "Mock dependencies", "Measure coverage" },
                _ => new[] { "Initialize project", "Configure dependencies", "Implement core features", "Add error handling", "Deploy application" }
            };
            
            return step <= stepTitles.Length ? stepTitles[step - 1] : $"Complete {topic.ToLower()} implementation";
        }
    }
}