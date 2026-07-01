import { Injectable, Pipe, PipeTransform } from '@angular/core';
import { DatePipe } from '@angular/common';

@Injectable({
  providedIn: 'root',
})
@Pipe({
  name: 'dateformat',
})
export class DateformatPipe implements PipeTransform {
  transform(value: string, ...args: unknown[]): any {
    let dateObj = new DatePipe('en-US');
    let transformedDate = dateObj.transform(value, 'dd-MMM-yyyy');
    return transformedDate;
  }
}
