export default function VendorGrid({ html }: { html: string }) {
  return (
    <div style={{ overflow: "scroll", height: 150 }}
      dangerouslySetInnerHTML={{ __html: html }}
    />
  );
}
