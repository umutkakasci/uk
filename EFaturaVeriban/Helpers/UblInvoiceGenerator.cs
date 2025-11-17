using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Xml;
using EFaturaVeriban.Models;
using EFaturaVeriban.Models.Enums;

namespace EFaturaVeriban.Helpers
{
    /// <summary>
    /// UBL-TR 1.2 Formatında E-Fatura XML Oluşturucu
    /// </summary>
    public class UblInvoiceGenerator
    {
        private const string UblNamespace = "urn:oasis:names:specification:ubl:schema:xsd:Invoice-2";
        private const string CacNamespace = "urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2";
        private const string CbcNamespace = "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2";
        private const string CctNamespace = "urn:un:unece:uncefact:data:specification:CoreComponentTypeSchemaModule:2";
        private const string DsNamespace = "http://www.w3.org/2000/09/xmldsig#";
        private const string XadesNamespace = "http://uri.etsi.org/01903/v1.3.2#";
        private const string ExtNamespace = "urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2";

        /// <summary>
        /// Invoice modelinden UBL-TR XML oluşturur
        /// </summary>
        public string GenerateUblXml(Invoice invoice)
        {
            if (invoice == null)
                throw new ArgumentNullException(nameof(invoice));

            // Toplamları hesapla
            invoice.CalculateTotals();

            var settings = new XmlWriterSettings
            {
                Indent = true,
                IndentChars = "  ",
                Encoding = Encoding.UTF8,
                OmitXmlDeclaration = false
            };

            var sb = new StringBuilder();
            using (var writer = XmlWriter.Create(sb, settings))
            {
                writer.WriteStartDocument();

                // Root element: Invoice
                writer.WriteStartElement("Invoice", UblNamespace);
                writer.WriteAttributeString("xmlns", "cac", null, CacNamespace);
                writer.WriteAttributeString("xmlns", "cbc", null, CbcNamespace);
                writer.WriteAttributeString("xmlns", "cct", null, CctNamespace);
                writer.WriteAttributeString("xmlns", "ds", null, DsNamespace);
                writer.WriteAttributeString("xmlns", "xades", null, XadesNamespace);
                writer.WriteAttributeString("xmlns", "ext", null, ExtNamespace);

                // UBL Extensions (İmza için yer tutucu)
                WriteUblExtensions(writer);

                // UBL Version
                writer.WriteElementString("UBLVersionID", CbcNamespace, "2.1");
                writer.WriteElementString("CustomizationID", CbcNamespace, "TR1.2");
                writer.WriteElementString("ProfileID", CbcNamespace, invoice.InvoiceType.ToString());

                // ID ve UUID
                writer.WriteElementString("ID", CbcNamespace, invoice.InvoiceNumber);
                writer.WriteElementString("UUID", CbcNamespace, invoice.UUID);

                // Copy Indicator
                writer.WriteElementString("CopyIndicator", CbcNamespace, "false");

                // Issue Date and Time
                writer.WriteElementString("IssueDate", CbcNamespace, invoice.IssueDate.ToString("yyyy-MM-dd"));
                writer.WriteElementString("IssueTime", CbcNamespace, invoice.IssueTime.ToString(@"hh\:mm\:ss"));

                // Invoice Type Code (SATIS, IADE, vb.)
                writer.WriteElementString("InvoiceTypeCode", CbcNamespace, "SATIS");

                // Notes
                if (invoice.Notes != null && invoice.Notes.Any())
                {
                    foreach (var note in invoice.Notes)
                    {
                        writer.WriteElementString("Note", CbcNamespace, note);
                    }
                }

                // Document Currency Code
                writer.WriteElementString("DocumentCurrencyCode", CbcNamespace, invoice.DocumentCurrencyCode.ToString());

                // Pricing Currency Code (opsiyonel)
                if (invoice.PricingCurrencyCode.HasValue)
                {
                    writer.WriteElementString("PricingCurrencyCode", CbcNamespace, invoice.PricingCurrencyCode.Value.ToString());
                }

                // Order Reference (opsiyonel)
                if (!string.IsNullOrEmpty(invoice.OrderReferenceID))
                {
                    writer.WriteStartElement("OrderReference", CacNamespace);
                    writer.WriteElementString("ID", CbcNamespace, invoice.OrderReferenceID);
                    writer.WriteEndElement();
                }

                // Despatch Document Reference (opsiyonel)
                if (!string.IsNullOrEmpty(invoice.DespatchDocumentReference))
                {
                    writer.WriteStartElement("DespatchDocumentReference", CacNamespace);
                    writer.WriteElementString("ID", CbcNamespace, invoice.DespatchDocumentReference);
                    writer.WriteEndElement();
                }

                // Signature
                WriteSignature(writer, invoice);

                // Accounting Supplier Party
                WriteParty(writer, "AccountingSupplierParty", invoice.Supplier);

                // Accounting Customer Party
                WriteParty(writer, "AccountingCustomerParty", invoice.Customer);

                // Payment Means (opsiyonel)
                if (!string.IsNullOrEmpty(invoice.PaymentMeansCode))
                {
                    WritePaymentMeans(writer, invoice);
                }

                // Tax Total
                WriteTaxTotal(writer, invoice);

                // Legal Monetary Total
                WriteLegalMonetaryTotal(writer, invoice.MonetaryTotal);

                // Invoice Lines
                foreach (var line in invoice.InvoiceLines)
                {
                    WriteInvoiceLine(writer, line);
                }

                writer.WriteEndElement(); // Invoice
                writer.WriteEndDocument();
            }

            return sb.ToString();
        }

        private void WriteUblExtensions(XmlWriter writer)
        {
            writer.WriteStartElement("UBLExtensions", ExtNamespace);
            writer.WriteStartElement("UBLExtension", ExtNamespace);
            writer.WriteStartElement("ExtensionContent", ExtNamespace);
            writer.WriteComment(" İmza buraya eklenecek ");
            writer.WriteEndElement(); // ExtensionContent
            writer.WriteEndElement(); // UBLExtension
            writer.WriteEndElement(); // UBLExtensions
        }

        private void WriteSignature(XmlWriter writer, Invoice invoice)
        {
            writer.WriteStartElement("Signature", CacNamespace);
            writer.WriteElementString("ID", CbcNamespace, "urn:oasis:names:specification:ubl:signature:Invoice");

            writer.WriteStartElement("SignatoryParty", CacNamespace);

            writer.WriteStartElement("PartyIdentification", CacNamespace);
            WriteIdWithScheme(writer, invoice.SignatureVKN ?? invoice.Supplier.VKN, "VKN");
            writer.WriteEndElement();

            writer.WriteStartElement("PartyName", CacNamespace);
            writer.WriteElementString("Name", CbcNamespace, invoice.SignaturePartyName ?? invoice.Supplier.Name);
            writer.WriteEndElement();

            writer.WriteEndElement(); // SignatoryParty

            writer.WriteStartElement("DigitalSignatureAttachment", CacNamespace);
            writer.WriteStartElement("ExternalReference", CacNamespace);
            writer.WriteElementString("URI", CbcNamespace, "#Signature_" + invoice.UUID);
            writer.WriteEndElement();
            writer.WriteEndElement();

            writer.WriteEndElement(); // Signature
        }

        private void WriteParty(XmlWriter writer, string elementName, Party party)
        {
            writer.WriteStartElement(elementName, CacNamespace);
            writer.WriteStartElement("Party", CacNamespace);

            // Party Identification (VKN/TCKN)
            if (!string.IsNullOrEmpty(party.VKN))
            {
                writer.WriteStartElement("PartyIdentification", CacNamespace);
                WriteIdWithScheme(writer, party.VKN, "VKN");
                writer.WriteEndElement();
            }
            else if (!string.IsNullOrEmpty(party.TCKN))
            {
                writer.WriteStartElement("PartyIdentification", CacNamespace);
                WriteIdWithScheme(writer, party.TCKN, "TCKN");
                writer.WriteEndElement();
            }

            // Party Name
            if (!string.IsNullOrEmpty(party.Name))
            {
                writer.WriteStartElement("PartyName", CacNamespace);
                writer.WriteElementString("Name", CbcNamespace, party.Name);
                writer.WriteEndElement();
            }

            // Postal Address
            WriteAddress(writer, party.Address);

            // Party Tax Scheme
            if (!string.IsNullOrEmpty(party.TaxOffice))
            {
                writer.WriteStartElement("PartyTaxScheme", CacNamespace);
                writer.WriteStartElement("TaxScheme", CacNamespace);
                writer.WriteElementString("Name", CbcNamespace, party.TaxOffice);
                writer.WriteEndElement();
                writer.WriteEndElement();
            }

            // Contact
            if (!string.IsNullOrEmpty(party.Telephone) || !string.IsNullOrEmpty(party.Email))
            {
                writer.WriteStartElement("Contact", CacNamespace);
                if (!string.IsNullOrEmpty(party.Telephone))
                    writer.WriteElementString("Telephone", CbcNamespace, party.Telephone);
                if (!string.IsNullOrEmpty(party.Fax))
                    writer.WriteElementString("Telefax", CbcNamespace, party.Fax);
                if (!string.IsNullOrEmpty(party.Email))
                    writer.WriteElementString("ElectronicMail", CbcNamespace, party.Email);
                writer.WriteEndElement();
            }

            writer.WriteEndElement(); // Party
            writer.WriteEndElement(); // AccountingSupplierParty/AccountingCustomerParty
        }

        private void WriteAddress(XmlWriter writer, Address address)
        {
            if (address == null) return;

            writer.WriteStartElement("PostalAddress", CacNamespace);

            if (!string.IsNullOrEmpty(address.Room))
                writer.WriteElementString("Room", CbcNamespace, address.Room);
            if (!string.IsNullOrEmpty(address.StreetName))
                writer.WriteElementString("StreetName", CbcNamespace, address.StreetName);
            if (!string.IsNullOrEmpty(address.BuildingName))
                writer.WriteElementString("BuildingName", CbcNamespace, address.BuildingName);
            if (!string.IsNullOrEmpty(address.BuildingNumber))
                writer.WriteElementString("BuildingNumber", CbcNamespace, address.BuildingNumber);
            if (!string.IsNullOrEmpty(address.District))
                writer.WriteElementString("District", CbcNamespace, address.District);
            if (!string.IsNullOrEmpty(address.CitySubdivisionName))
                writer.WriteElementString("CitySubdivisionName", CbcNamespace, address.CitySubdivisionName);
            if (!string.IsNullOrEmpty(address.CityName))
                writer.WriteElementString("CityName", CbcNamespace, address.CityName);
            if (!string.IsNullOrEmpty(address.PostalZone))
                writer.WriteElementString("PostalZone", CbcNamespace, address.PostalZone);

            writer.WriteStartElement("Country", CacNamespace);
            writer.WriteElementString("Name", CbcNamespace, address.Country ?? "TR");
            writer.WriteEndElement();

            writer.WriteEndElement(); // PostalAddress
        }

        private void WritePaymentMeans(XmlWriter writer, Invoice invoice)
        {
            writer.WriteStartElement("PaymentMeans", CacNamespace);
            writer.WriteElementString("PaymentMeansCode", CbcNamespace, invoice.PaymentMeansCode);
            if (!string.IsNullOrEmpty(invoice.PaymentNote))
                writer.WriteElementString("InstructionNote", CbcNamespace, invoice.PaymentNote);
            if (invoice.PaymentDueDate.HasValue)
                writer.WriteElementString("PaymentDueDate", CbcNamespace, invoice.PaymentDueDate.Value.ToString("yyyy-MM-dd"));
            writer.WriteEndElement();
        }

        private void WriteTaxTotal(XmlWriter writer, Invoice invoice)
        {
            writer.WriteStartElement("TaxTotal", CacNamespace);
            WriteAmount(writer, "TaxAmount", invoice.MonetaryTotal.TaxInclusiveAmount - invoice.MonetaryTotal.TaxExclusiveAmount, invoice.DocumentCurrencyCode.ToString());

            // Group by tax type, rate, and exemption info
            var taxGroups = invoice.InvoiceLines
                .SelectMany(l => l.TaxTotals.SelectMany(t => t.TaxSubtotals))
                .GroupBy(t => new { t.TaxType, t.TaxPercent, t.TaxExemptionReason, t.TaxExemptionReasonCode })
                .Select(g => new
                {
                    TaxType = g.Key.TaxType,
                    TaxPercent = g.Key.TaxPercent,
                    TaxableAmount = g.Sum(t => t.TaxableAmount),
                    TaxAmount = g.Sum(t => t.TaxAmount),
                    TaxExemptionReason = g.Key.TaxExemptionReason,
                    TaxExemptionReasonCode = g.Key.TaxExemptionReasonCode
                });

            foreach (var taxGroup in taxGroups)
            {
                writer.WriteStartElement("TaxSubtotal", CacNamespace);
                WriteAmount(writer, "TaxableAmount", taxGroup.TaxableAmount, invoice.DocumentCurrencyCode.ToString());
                WriteAmount(writer, "TaxAmount", taxGroup.TaxAmount, invoice.DocumentCurrencyCode.ToString());

                // Percent yazılırken %0 ise ve muafiyet varsa yazma
                if (taxGroup.TaxPercent > 0 || string.IsNullOrWhiteSpace(taxGroup.TaxExemptionReason))
                {
                    writer.WriteElementString("Percent", CbcNamespace, taxGroup.TaxPercent.ToString("0.##", CultureInfo.InvariantCulture));
                }

                writer.WriteStartElement("TaxCategory", CacNamespace);

                // Vergi muafiyeti varsa önce muafiyet bilgilerini yaz
                if (!string.IsNullOrWhiteSpace(taxGroup.TaxExemptionReasonCode))
                {
                    writer.WriteElementString("TaxExemptionReasonCode", CbcNamespace, taxGroup.TaxExemptionReasonCode);
                }

                if (!string.IsNullOrWhiteSpace(taxGroup.TaxExemptionReason))
                {
                    writer.WriteElementString("TaxExemptionReason", CbcNamespace, taxGroup.TaxExemptionReason);
                }

                writer.WriteStartElement("TaxScheme", CacNamespace);
                writer.WriteElementString("Name", CbcNamespace, taxGroup.TaxType.ToString());
                writer.WriteElementString("TaxTypeCode", CbcNamespace, ((int)taxGroup.TaxType).ToString("D4"));
                writer.WriteEndElement();
                writer.WriteEndElement();

                writer.WriteEndElement(); // TaxSubtotal
            }

            writer.WriteEndElement(); // TaxTotal
        }

        private void WriteLegalMonetaryTotal(XmlWriter writer, MonetaryTotal total)
        {
            writer.WriteStartElement("LegalMonetaryTotal", CacNamespace);
            WriteAmount(writer, "LineExtensionAmount", total.LineExtensionAmount, "TRY");
            WriteAmount(writer, "TaxExclusiveAmount", total.TaxExclusiveAmount, "TRY");
            WriteAmount(writer, "TaxInclusiveAmount", total.TaxInclusiveAmount, "TRY");
            if (total.AllowanceTotalAmount > 0)
                WriteAmount(writer, "AllowanceTotalAmount", total.AllowanceTotalAmount, "TRY");
            if (total.ChargeTotalAmount > 0)
                WriteAmount(writer, "ChargeTotalAmount", total.ChargeTotalAmount, "TRY");
            if (total.PrepaidAmount > 0)
                WriteAmount(writer, "PrepaidAmount", total.PrepaidAmount, "TRY");
            WriteAmount(writer, "PayableAmount", total.PayableAmount, "TRY");
            writer.WriteEndElement();
        }

        private void WriteInvoiceLine(XmlWriter writer, InvoiceLine line)
        {
            writer.WriteStartElement("InvoiceLine", CacNamespace);
            writer.WriteElementString("ID", CbcNamespace, line.LineNumber.ToString());

            // Quantity
            writer.WriteStartElement("InvoicedQuantity", CbcNamespace);
            writer.WriteAttributeString("unitCode", line.UnitCode);
            writer.WriteValue(line.Quantity.ToString("0.####", CultureInfo.InvariantCulture));
            writer.WriteEndElement();

            // Line Extension Amount
            WriteAmount(writer, "LineExtensionAmount", line.LineExtensionAmount, "TRY");

            // Allowance Charge (opsiyonel)
            if (line.AllowanceAmount > 0)
            {
                writer.WriteStartElement("AllowanceCharge", CacNamespace);
                writer.WriteElementString("ChargeIndicator", CbcNamespace, "false");
                WriteAmount(writer, "Amount", line.AllowanceAmount, "TRY");
                writer.WriteEndElement();
            }

            // Tax Total
            if (line.TaxTotals != null && line.TaxTotals.Any())
            {
                foreach (var taxTotal in line.TaxTotals)
                {
                    writer.WriteStartElement("TaxTotal", CacNamespace);
                    WriteAmount(writer, "TaxAmount", taxTotal.TaxAmount, "TRY");

                    foreach (var taxSubtotal in taxTotal.TaxSubtotals)
                    {
                        writer.WriteStartElement("TaxSubtotal", CacNamespace);
                        WriteAmount(writer, "TaxableAmount", taxSubtotal.TaxableAmount, "TRY");
                        WriteAmount(writer, "TaxAmount", taxSubtotal.TaxAmount, "TRY");

                        // Percent yazılırken %0 ise ve muafiyet varsa yazma
                        if (taxSubtotal.TaxPercent > 0 || string.IsNullOrWhiteSpace(taxSubtotal.TaxExemptionReason))
                        {
                            writer.WriteElementString("Percent", CbcNamespace, taxSubtotal.TaxPercent.ToString("0.##", CultureInfo.InvariantCulture));
                        }

                        writer.WriteStartElement("TaxCategory", CacNamespace);

                        // Vergi muafiyeti varsa önce muafiyet bilgilerini yaz
                        if (!string.IsNullOrWhiteSpace(taxSubtotal.TaxExemptionReasonCode))
                        {
                            writer.WriteElementString("TaxExemptionReasonCode", CbcNamespace, taxSubtotal.TaxExemptionReasonCode);
                        }

                        if (!string.IsNullOrWhiteSpace(taxSubtotal.TaxExemptionReason))
                        {
                            writer.WriteElementString("TaxExemptionReason", CbcNamespace, taxSubtotal.TaxExemptionReason);
                        }

                        writer.WriteStartElement("TaxScheme", CacNamespace);
                        writer.WriteElementString("Name", CbcNamespace, taxSubtotal.TaxType.ToString());
                        writer.WriteElementString("TaxTypeCode", CbcNamespace, ((int)taxSubtotal.TaxType).ToString("D4"));
                        writer.WriteEndElement();
                        writer.WriteEndElement();

                        writer.WriteEndElement(); // TaxSubtotal
                    }

                    writer.WriteEndElement(); // TaxTotal
                }
            }

            // Item
            writer.WriteStartElement("Item", CacNamespace);
            writer.WriteElementString("Name", CbcNamespace, line.Name);
            if (!string.IsNullOrEmpty(line.Description))
                writer.WriteElementString("Description", CbcNamespace, line.Description);

            if (!string.IsNullOrEmpty(line.SellersItemIdentification))
            {
                writer.WriteStartElement("SellersItemIdentification", CacNamespace);
                writer.WriteElementString("ID", CbcNamespace, line.SellersItemIdentification);
                writer.WriteEndElement();
            }

            writer.WriteEndElement(); // Item

            // Price
            writer.WriteStartElement("Price", CacNamespace);
            WriteAmount(writer, "PriceAmount", line.Price, "TRY");
            writer.WriteEndElement();

            writer.WriteEndElement(); // InvoiceLine
        }

        private void WriteAmount(XmlWriter writer, string elementName, decimal amount, string currencyCode)
        {
            writer.WriteStartElement(elementName, CbcNamespace);
            writer.WriteAttributeString("currencyID", currencyCode);
            writer.WriteValue(amount.ToString("0.00", CultureInfo.InvariantCulture));
            writer.WriteEndElement();
        }

        private void WriteIdWithScheme(XmlWriter writer, string id, string schemeId)
        {
            writer.WriteStartElement("ID", CbcNamespace);
            writer.WriteAttributeString("schemeID", schemeId);
            writer.WriteValue(id);
            writer.WriteEndElement();
        }
    }
}
