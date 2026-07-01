import { DatePipe } from '@angular/common';
import { Pipe, PipeTransform } from '@angular/core';
@Pipe({
  name: 'customDate'
})
export class CustomDatePipe implements PipeTransform {
  transform(date: Date | string, format: string = 'yyyy-MM-dd'): unknown {
    date = new Date(date);  // if orginal type was a string
    return new DatePipe('en-US').transform(date, format);
  }
}
