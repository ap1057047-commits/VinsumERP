export function printBill(elementId: string) {
  const divToPrint = document.getElementById(elementId);
  if (!divToPrint) return;

  const win = window.open("", "", "width=1200,height=800");
  if (!win) return;

  win.document.write(`
    <html>
      <head>
        <title>Bill Print</title>
        <style>
          body {
            font-family: Arial, sans-serif;
            padding: 20px;
            color: #000;
          }

          table {
            width: 100%;
            border-collapse: collapse;
            font-size: 12px;
            page-break-inside: avoid;
          }

          th, td {
            border: 1px solid #000;
            padding: 6px;
            text-align: left;
            vertical-align: top;
          }

          th {
            background: #f0f0f0;
          }

          .text-right {
            text-align: right;
          }

          .text-center {
            text-align: center;
          }

          .no-border {
            border: none !important;
          }

          img {
            max-width: 260px;
            max-height: 120px;
            width: auto;
            height: auto;
            object-fit: contain;
            page-break-inside: avoid;
            break-inside: avoid;
          }

          @media print {
            @page {
              size: A4;
              margin: 12mm;
            }

            body {
              padding: 0;
            }
          }
        </style>
      </head>
      <body>
        ${divToPrint.outerHTML}
      </body>
    </html>
  `);

  win.document.close();
  win.focus();
  win.print();
  win.close();
}
