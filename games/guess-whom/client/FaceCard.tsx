import type { Face } from "./sets";

type Props = {
  face: Face;
  selected?: boolean;
  crossedOut?: boolean;
  onClick?: () => void;
};

export default function FaceCard({ face, selected = false, crossedOut = false, onClick }: Props) {
  let className = "gw-card";
  if (selected) className += " gw-card-selected";
  if (crossedOut) className += " gw-card-crossed";
  if (onClick) className += " gw-card-clickable";

  const contents = (
    <>
      <span className="gw-card-picture">
        <img src={face.image} alt="" />
      </span>
      <span className="gw-card-name">{face.name}</span>
    </>
  );

  if (onClick) {
    return (
      <button type="button" className={className} onClick={onClick}>
        {contents}
      </button>
    );
  }
  return <div className={className}>{contents}</div>;
}
