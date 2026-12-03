import defaultLogo from "../../../client/src/assets/default-logo.png";

type SetInfo = {
  name?: string;
  description?: string;
};

export type Face = {
  id: string;
  name: string;
  image: string;
};

export type CharacterSet = {
  id: string;
  name: string;
  description: string;
  logo: string;
  faces: Face[];
};

const infos = import.meta.glob<SetInfo>("../sets/*/set.json", { eager: true, import: "default" });
const logos = import.meta.glob<string>("../sets/*/logo.png", { eager: true, import: "default" });
const images = import.meta.glob<string>("../sets/*/faces/*.png", { eager: true, import: "default" });

function setIdFromPath(path: string): string {
  return path.match(/sets\/([^/]+)\//)?.[1] ?? path;
}

function faceIdFromPath(path: string): string {
  return path.match(/faces\/([^/]+)\.png$/)?.[1] ?? path;
}

function displayName(id: string): string {
  return id.charAt(0).toUpperCase() + id.slice(1).replace(/[-_]/g, " ");
}

function facesForSet(setId: string): Face[] {
  const faces: Face[] = [];
  for (const [path, image] of Object.entries(images)) {
    if (setIdFromPath(path) === setId) {
      const id = faceIdFromPath(path);
      faces.push({ id, name: displayName(id), image });
    }
  }
  faces.sort((a, b) => a.name.localeCompare(b.name));
  return faces;
}

function logoForSet(setId: string): string {
  for (const [path, logo] of Object.entries(logos)) {
    if (setIdFromPath(path) === setId) {
      return logo;
    }
  }
  return defaultLogo;
}

export const characterSets: CharacterSet[] = [];
for (const [path, info] of Object.entries(infos)) {
  const id = setIdFromPath(path);
  const faces = facesForSet(id);
  if (faces.length >= 2) {
    characterSets.push({ id, name: info.name ?? displayName(id), description: info.description ?? "", logo: logoForSet(id), faces });
  }
}
characterSets.sort((a, b) => a.name.localeCompare(b.name));

export function findSet(id: string | null): CharacterSet | undefined {
  return characterSets.find((set) => set.id === id);
}

export function findFace(set: CharacterSet | undefined, id: string | null): Face | undefined {
  return set?.faces.find((face) => face.id === id);
}
