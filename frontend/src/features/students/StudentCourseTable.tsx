import { Table } from '@mantine/core';
import type { StudentDetails } from '../../api/types';
import { formatTaka } from '../../utils/money';

/** Fee, discount and payable of each course, with the totals. */
export function StudentCourseTable({ student }: { student: StudentDetails }) {
  return (
    <Table>
      <Table.Thead>
        <Table.Tr>
          <Table.Th>Course</Table.Th>
          <Table.Th ta="right">Fee</Table.Th>
          <Table.Th ta="right">Discount</Table.Th>
          <Table.Th ta="right">Payable</Table.Th>
        </Table.Tr>
      </Table.Thead>
      <Table.Tbody>
        {student.courses.map((course) => (
          <Table.Tr key={course.courseId}>
            <Table.Td>{course.name}</Table.Td>
            <Table.Td ta="right">{formatTaka(course.fee)}</Table.Td>
            <Table.Td ta="right">{formatTaka(course.discount)}</Table.Td>
            <Table.Td ta="right">{formatTaka(course.payable)}</Table.Td>
          </Table.Tr>
        ))}
      </Table.Tbody>
      <Table.Tfoot>
        <Table.Tr fw={700}>
          <Table.Td>Total ({student.discountPercent}% discount)</Table.Td>
          <Table.Td ta="right">{formatTaka(student.totalFee)}</Table.Td>
          <Table.Td ta="right">{formatTaka(student.totalDiscount)}</Table.Td>
          <Table.Td ta="right">{formatTaka(student.totalPayable)}</Table.Td>
        </Table.Tr>
      </Table.Tfoot>
    </Table>
  );
}
