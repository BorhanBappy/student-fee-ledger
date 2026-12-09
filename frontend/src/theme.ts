import { Card, createTheme, Table, type MantineColorsTuple } from '@mantine/core';

/** Ballpoint-pen blue, the main color. Shade 8 is the filled buttons and the header. */
const ink: MantineColorsTuple = [
  '#eef1fb', '#dbe1f4', '#b4c0e8', '#8a9cdc', '#667dd2',
  '#4f6acc', '#3f5bc0', '#304aa6', '#1f3a93', '#172c72',
];

export const theme = createTheme({
  colors: { ink },
  primaryColor: 'ink',
  primaryShade: 8,
  defaultRadius: 'sm',
  components: {
    Card: Card.extend({ defaultProps: { withBorder: true, padding: 'lg' } }),
    Table: Table.extend({ defaultProps: { verticalSpacing: 'sm', highlightOnHover: true } }),
  },
});
