import { HubConnectionBuilder, type HubConnection } from "@microsoft/signalr";

export function connect(
  onConnected: (connection: HubConnection) => Promise<void>,
  onError: (message: string) => void,
): HubConnection {
  const connection = new HubConnectionBuilder().withUrl("/hub").withAutomaticReconnect().build();
  const run = () => onConnected(connection).catch((e) => onError(friendlyError(e)));
  connection.onreconnected(run);
  connection.onclose(() => onError("Error: Lost connection to the server."));
  connection.start().then(run, (e) => onError(friendlyError(e)));
  return connection;
}

export function friendlyError(error: unknown): string {
  const message = error instanceof Error ? error.message : String(error);
  const marker = "HubException: ";
  return message.includes(marker) ? `Error: ${message.slice(message.indexOf(marker) + marker.length)}` : "Error: Couldn't reach the server.";
}
