export default function PageHeader({ title }: { title: string }) {
  return (
    <div className="bg-[#dc3545] text-white text-center font-bold text-sm py-2 mb-4">
      {title}
    </div>
  );
}
