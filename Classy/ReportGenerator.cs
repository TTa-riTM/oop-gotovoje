using iTextSharp;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Pstman
{
    public class ReportGenerator
    {
        private DB db;

        private iTextSharp.text.Font titleFont;
        private iTextSharp.text.Font headerFont;
        private iTextSharp.text.Font normalFont;
        private iTextSharp.text.Font smallFont;

        public ReportGenerator()
        {
            db = new DB();

           
            string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
            BaseFont baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);

            titleFont = new iTextSharp.text.Font(baseFont, 16, iTextSharp.text.Font.BOLD);
            headerFont = new iTextSharp.text.Font(baseFont, 12, iTextSharp.text.Font.BOLD);
            normalFont = new iTextSharp.text.Font(baseFont, 10, iTextSharp.text.Font.NORMAL);
            smallFont = new iTextSharp.text.Font(baseFont, 8, iTextSharp.text.Font.NORMAL);
        }

        // 1. Отчет: Какие клиенты выписывают данную газету
        public void GenerateClientsByPublicationReport(int publicationId, string filePath)
        {
            try
            {
                
                string query = @"SELECT c.ClientID, c.LastName, c.FirstName, c.MiddleName, 
                                c.Address, c.Phone, p.Title,
                                s.StartDate, s.EndDate
                                FROM Subscriptions s
                                JOIN Clients c ON s.ClientID = c.ClientID
                                JOIN Publications p ON s.PublicationID = p.PublicationID
                                WHERE s.PublicationID = @PublicationID 
                                AND CURDATE() BETWEEN s.StartDate AND s.EndDate
                                ORDER BY c.LastName, c.FirstName";

                var parameter = new MySqlConnector.MySqlParameter("@PublicationID", publicationId);
                var clients = new List<object[]>();

                using (var reader = db.ExecuteReader(query, parameter))
                {
                    while (reader.Read())
                    {
                        clients.Add(new object[]
                        {
                            reader["LastName"].ToString() + " " +
                            reader["FirstName"].ToString() + " " +
                            reader["MiddleName"].ToString(),
                            reader["Address"].ToString(),
                            reader["Phone"].ToString(),
                            Convert.ToDateTime(reader["StartDate"]).ToString("dd.MM.yyyy"),
                            Convert.ToDateTime(reader["EndDate"]).ToString("dd.MM.yyyy")
                        });
                    }
                }

                
                Document document = new Document(PageSize.A4);
                PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
                document.Open();

                
                Paragraph title = new Paragraph($"Отчет: Клиенты, выписывающие издание", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                title.SpacingAfter = 20f;
                document.Add(title);

                
                string publicationQuery = "SELECT Title, Type FROM Publications WHERE PublicationID = @PublicationID";
                var pubParam = new MySqlConnector.MySqlParameter("@PublicationID", publicationId);
                string publicationTitle = "";
                string publicationType = "";

                using (var reader = db.ExecuteReader(publicationQuery, pubParam))
                {
                    if (reader.Read())
                    {
                        publicationTitle = reader["Title"].ToString();
                        publicationType = reader["Type"].ToString();
                    }
                }

                Paragraph pubInfo = new Paragraph($"Издание: {publicationTitle} ({publicationType})", headerFont);
                pubInfo.SpacingAfter = 10f;
                document.Add(pubInfo);

                Paragraph dateInfo = new Paragraph($"Дата формирования отчета: {DateTime.Now:dd.MM.yyyy HH:mm}", normalFont);
                dateInfo.SpacingAfter = 20f;
                document.Add(dateInfo);

                
                PdfPTable table = new PdfPTable(5);
                table.WidthPercentage = 100;
                
                table.SetWidths(new float[] { 3f, 3f, 2f, 1.5f, 1.5f });

                
                table.AddCell(new PdfPCell(new Phrase("ФИО клиента", headerFont)));
                table.AddCell(new PdfPCell(new Phrase("Адрес", headerFont)));
                table.AddCell(new PdfPCell(new Phrase("Телефон", headerFont)));
                table.AddCell(new PdfPCell(new Phrase("Начало подписки", headerFont)));
                table.AddCell(new PdfPCell(new Phrase("Окончание подписки", headerFont)));

                
                foreach (var client in clients)
                {
                    for (int i = 0; i < 5; i++)
                    {
                        table.AddCell(new PdfPCell(new Phrase(client[i].ToString(), normalFont)));
                    }
                }

                document.Add(table);

                
                Paragraph summary = new Paragraph($"\n\nВсего клиентов: {clients.Count}", headerFont);
                summary.SpacingBefore = 20f;
                document.Add(summary);

                document.Close();

                MessageBox.Show($"Отчет успешно сохранен в файл: {filePath}", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании отчета: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 2. Отчет: Номенклатура газет и количество поступлений
        public void GeneratePublicationsDeliveryReport(DateTime startDate, DateTime endDate, string filePath)
        {
            try
            {
                
                string query = @"SELECT p.PublicationID, p.Title, p.Type,
                                COUNT(d.DeliveryID) AS DeliveryCount,
                                SUM(d.Quantity) AS TotalQuantity
                                FROM Publications p
                                LEFT JOIN Deliveries d ON p.PublicationID = d.PublicationID
                                AND d.DeliveryDate BETWEEN @StartDate AND @EndDate
                                GROUP BY p.PublicationID, p.Title, p.Type
                                ORDER BY p.Title";

                var parameters = new[]
                {
                    new MySqlConnector.MySqlParameter("@StartDate", startDate),
                    new MySqlConnector.MySqlParameter("@EndDate", endDate)
                };

                var data = new List<object[]>();
                int totalDeliveries = 0;
                int totalQuantity = 0;

                using (var reader = db.ExecuteReader(query, parameters))
                {
                    while (reader.Read())
                    {
                        int deliveryCount = Convert.ToInt32(reader["DeliveryCount"]);
                        int totalQty = Convert.ToInt32(reader["TotalQuantity"]);

                        data.Add(new object[]
                        {
                            reader["Title"].ToString(),
                            reader["Type"].ToString(),
                            deliveryCount,
                            totalQty
                        });

                        totalDeliveries += deliveryCount;
                        totalQuantity += totalQty;
                    }
                }

               
                Document document = new Document(PageSize.A4);
                PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
                document.Open();

                
                Paragraph title = new Paragraph("Отчет: Номенклатура газет и количество поступлений", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                title.SpacingAfter = 20f;
                document.Add(title);

                
                Paragraph period = new Paragraph($"Период: с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}", headerFont);
                period.SpacingAfter = 10f;
                document.Add(period);

                Paragraph dateInfo = new Paragraph($"Дата формирования отчета: {DateTime.Now:dd.MM.yyyy HH:mm}", normalFont);
                dateInfo.SpacingAfter = 20f;
                document.Add(dateInfo);

                
                PdfPTable table = new PdfPTable(4);
                table.WidthPercentage = 100;
                
                table.SetWidths(new float[] { 4f, 2f, 2f, 2f });

               
                table.AddCell(new PdfPCell(new Phrase("Название издания", headerFont)));
                table.AddCell(new PdfPCell(new Phrase("Тип", headerFont)));
                table.AddCell(new PdfPCell(new Phrase("Кол-во поступлений", headerFont)));
                table.AddCell(new PdfPCell(new Phrase("Общее кол-во", headerFont)));

               
                foreach (var item in data)
                {
                    for (int i = 0; i < 4; i++)
                    {
                        table.AddCell(new PdfPCell(new Phrase(item[i].ToString(), normalFont)));
                    }
                }

                document.Add(table);

                
                Paragraph summary = new Paragraph($"\n\nИтого за период:", headerFont);
                summary.SpacingBefore = 20f;
                document.Add(summary);

                Paragraph totals = new Paragraph($"Всего поступлений: {totalDeliveries}\n" +
                                               $"Общее количество экземпляров: {totalQuantity} шт.", normalFont);
                totals.SpacingBefore = 10f;
                document.Add(totals);

                document.Close();

                MessageBox.Show($"Отчет успешно сохранен в файл: {filePath}", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании отчета: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 3. Отчет: Справка о почтальонах и отчет об их работе
        public void GeneratePostalWorkersReport(int? workerId, string filePath)
        {
            try
            {
                string query = "";
                List<MySqlConnector.MySqlParameter> parameters = new List<MySqlConnector.MySqlParameter>();

                if (workerId.HasValue)
                {
                    
                    query = @"SELECT pw.WorkerID, pw.LastName, pw.FirstName, pw.MiddleName, 
                             pw.EmploymentDate,
                             COUNT(DISTINCT s.ClientID) AS ClientCount,
                             COUNT(s.SubscriptionID) AS SubscriptionCount,
                             GROUP_CONCAT(DISTINCT c.LastName, ' ', c.FirstName, ' ', c.MiddleName 
                             SEPARATOR '; ') AS ClientsList
                             FROM PostalWorkers pw
                             LEFT JOIN Subscriptions s ON pw.WorkerID = s.WorkerID
                             AND CURDATE() BETWEEN s.StartDate AND s.EndDate
                             LEFT JOIN Clients c ON s.ClientID = c.ClientID
                             WHERE pw.WorkerID = @WorkerID
                             GROUP BY pw.WorkerID, pw.LastName, pw.FirstName, pw.MiddleName, 
                             pw.EmploymentDate";

                    parameters.Add(new MySqlConnector.MySqlParameter("@WorkerID", workerId.Value));
                }
                else
                {
                   
                    query = @"SELECT pw.WorkerID, pw.LastName, pw.FirstName, pw.MiddleName, 
                             pw.EmploymentDate,
                             COUNT(DISTINCT s.ClientID) AS ClientCount,
                             COUNT(s.SubscriptionID) AS SubscriptionCount
                             FROM PostalWorkers pw
                             LEFT JOIN Subscriptions s ON pw.WorkerID = s.WorkerID
                             AND CURDATE() BETWEEN s.StartDate AND s.EndDate
                             GROUP BY pw.WorkerID, pw.LastName, pw.FirstName, pw.MiddleName, 
                             pw.EmploymentDate
                             ORDER BY pw.LastName, pw.FirstName";
                }

                var data = new List<object[]>();

                using (var reader = db.ExecuteReader(query, parameters.ToArray()))
                {
                    while (reader.Read())
                    {
                        DateTime empDate = Convert.ToDateTime(reader["EmploymentDate"]);
                        int experience = DateTime.Now.Year - empDate.Year;
                        if (empDate.Date > DateTime.Now.AddYears(-experience)) experience--;

                        data.Add(new object[]
                        {
                            reader["LastName"].ToString() + " " +
                            reader["FirstName"].ToString() + " " +
                            reader["MiddleName"].ToString(),
                            empDate.ToString("dd.MM.yyyy"),
                            experience,
                            reader["ClientCount"].ToString(),
                            reader["SubscriptionCount"].ToString(),
                            workerId.HasValue ? reader["ClientsList"].ToString() : ""
                        });
                    }
                }

                
                Document document = new Document(PageSize.A4);
                PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
                document.Open();

                
                string reportTitle = workerId.HasValue ?
                    "Отчет: Справка о почтальоне" :
                    "Отчет: Справка о почтальонах";

                Paragraph title = new Paragraph(reportTitle, titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                title.SpacingAfter = 20f;
                document.Add(title);

                Paragraph dateInfo = new Paragraph($"Дата формирования отчета: {DateTime.Now:dd.MM.yyyy HH:mm}", normalFont);
                dateInfo.SpacingAfter = 20f;
                document.Add(dateInfo);

                
                PdfPTable table = new PdfPTable(5);
                table.WidthPercentage = 100;
                
                table.SetWidths(new float[] { 3f, 1.5f, 1f, 1f, 1f });

                
                table.AddCell(new PdfPCell(new Phrase("ФИО почтальона", headerFont)));
                table.AddCell(new PdfPCell(new Phrase("Дата приема", headerFont)));
                table.AddCell(new PdfPCell(new Phrase("Стаж (лет)", headerFont)));
                table.AddCell(new PdfPCell(new Phrase("Кол-во клиентов", headerFont)));
                table.AddCell(new PdfPCell(new Phrase("Кол-во подписок", headerFont)));

               
                foreach (var item in data)
                {
                    for (int i = 0; i < 5; i++)
                    {
                        table.AddCell(new PdfPCell(new Phrase(item[i].ToString(), normalFont)));
                    }
                }

                document.Add(table);

                
                if (workerId.HasValue && data.Count > 0)
                {
                    Paragraph details = new Paragraph("\n\nКлиенты почтальона:", headerFont);
                    details.SpacingBefore = 20f;
                    document.Add(details);

                    string[] clients = data[0][5].ToString().Split(';');
                    foreach (string client in clients)
                    {
                        if (!string.IsNullOrWhiteSpace(client))
                        {
                            Paragraph clientInfo = new Paragraph($"• {client.Trim()}", normalFont);
                            document.Add(clientInfo);
                        }
                    }
                }

               
                Paragraph summary = new Paragraph($"\n\nВсего почтальонов: {data.Count}", headerFont);
                summary.SpacingBefore = 20f;
                document.Add(summary);

                document.Close();

                MessageBox.Show($"Отчет успешно сохранен в файл: {filePath}", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании отчета: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 4. Общий отчет по всем активным подпискам
        public void GenerateActiveSubscriptionsReport(string filePath)
        {
            try
            {
                
                string query = @"SELECT c.LastName, c.FirstName, c.MiddleName, c.Address,
                                p.Title AS PublicationTitle, p.Type,
                                pw.LastName AS WorkerLastName, pw.FirstName AS WorkerFirstName,
                                s.StartDate, s.EndDate
                                FROM Subscriptions s
                                JOIN Clients c ON s.ClientID = c.ClientID
                                JOIN Publications p ON s.PublicationID = p.PublicationID
                                JOIN PostalWorkers pw ON s.WorkerID = pw.WorkerID
                                WHERE CURDATE() BETWEEN s.StartDate AND s.EndDate
                                ORDER BY c.LastName, c.FirstName, s.StartDate";

                var data = new List<object[]>();

                using (var reader = db.ExecuteReader(query))
                {
                    while (reader.Read())
                    {
                        data.Add(new object[]
                        {
                            reader["LastName"].ToString() + " " +
                            reader["FirstName"].ToString() + " " +
                            reader["MiddleName"].ToString(),
                            reader["Address"].ToString(),
                            reader["PublicationTitle"].ToString(),
                            reader["Type"].ToString(),
                            reader["WorkerLastName"].ToString() + " " +
                            reader["WorkerFirstName"].ToString(),
                            Convert.ToDateTime(reader["StartDate"]).ToString("dd.MM.yyyy"),
                            Convert.ToDateTime(reader["EndDate"]).ToString("dd.MM.yyyy")
                        });
                    }
                }

                
                Document document = new Document(PageSize.A4.Rotate()); 
                PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
                document.Open();

                
                Paragraph title = new Paragraph("Отчет: Активные подписки", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                title.SpacingAfter = 20f;
                document.Add(title);

                Paragraph dateInfo = new Paragraph($"Дата формирования отчета: {DateTime.Now:dd.MM.yyyy HH:mm}", normalFont);
                dateInfo.SpacingAfter = 10f;
                document.Add(dateInfo);

                Paragraph statusInfo = new Paragraph($"Статус: Активные подписки на {DateTime.Now:dd.MM.yyyy}", headerFont);
                statusInfo.SpacingAfter = 20f;
                document.Add(statusInfo);

                
                PdfPTable table = new PdfPTable(7);
                table.WidthPercentage = 100;
                
                table.SetWidths(new float[] { 2.5f, 2.5f, 2f, 1f, 2f, 1.5f, 1.5f });

                
                table.AddCell(new PdfPCell(new Phrase("Клиент", headerFont)));
                table.AddCell(new PdfPCell(new Phrase("Адрес", headerFont)));
                table.AddCell(new PdfPCell(new Phrase("Издание", headerFont)));
                table.AddCell(new PdfPCell(new Phrase("Тип", headerFont)));
                table.AddCell(new PdfPCell(new Phrase("Почтальон", headerFont)));
                table.AddCell(new PdfPCell(new Phrase("Начало", headerFont)));
                table.AddCell(new PdfPCell(new Phrase("Окончание", headerFont)));

               
                foreach (var item in data)
                {
                    for (int i = 0; i < 7; i++)
                    {
                        table.AddCell(new PdfPCell(new Phrase(item[i].ToString(), normalFont)));
                    }
                }

                document.Add(table);

                
                Paragraph summary = new Paragraph($"\n\nВсего активных подписок: {data.Count}", headerFont);
                summary.SpacingBefore = 20f;
                document.Add(summary);

                document.Close();

                MessageBox.Show($"Отчет успешно сохранен в файл: {filePath}", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании отчета: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}