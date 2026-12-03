import { useLayoutEffect, useRef, useState, type CSSProperties, type ReactNode } from "react";

type Props = {
  count: number;
  children: ReactNode;
};

const GAP = 8;
const NAME_HEIGHT = 1.6;

export default function FaceGrid({ count, children }: Props) {
  const box = useRef<HTMLDivElement>(null);
  const [layout, setLayout] = useState({ columns: 1, cardWidth: 0 });

  useLayoutEffect(() => {
    const element = box.current;
    if (!element) return;

    const fit = () => {
      const width = element.clientWidth;
      const height = element.clientHeight;
      const fontSize = parseFloat(getComputedStyle(element).fontSize);
      let best = { columns: 1, cardWidth: 0 };

      for (let columns = 1; columns <= count; columns++) {
        const rows = Math.ceil(count / columns);
        const byWidth = (width - GAP * (columns - 1)) / columns;
        const byHeight = (height - GAP * (rows - 1)) / rows - fontSize * NAME_HEIGHT;
        const cardWidth = Math.floor(Math.min(byWidth, byHeight));
        if (cardWidth > best.cardWidth) best = { columns, cardWidth };
      }
      setLayout(best);
    };

    fit();
    const observer = new ResizeObserver(fit);
    observer.observe(element);
    return () => observer.disconnect();
  }, [count]);

  return (
    <div className="gw-grid-box" ref={box}>
      <div
        className="gw-grid"
        style={{ gridTemplateColumns: `repeat(${layout.columns}, ${layout.cardWidth}px)`, gap: GAP, "--card-width": `${layout.cardWidth}px` } as CSSProperties}
      >
        {children}
      </div>
    </div>
  );
}
