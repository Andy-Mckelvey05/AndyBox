import { api } from "./api";

const localNames = ["localhost", "127.0.0.1", "0.0.0.0", "[::1]"];

export async function joinUrl(gameId: string): Promise<string> {
  const { protocol, hostname, port } = window.location;
  let host = hostname;
  if (localNames.includes(hostname)) {
    const { address } = await api<{ address: string | null }>("GET", "/lan-address");
    if (address) host = address;
  }
  return `${protocol}//${host}${port ? `:${port}` : ""}/join/${gameId}`;
}
