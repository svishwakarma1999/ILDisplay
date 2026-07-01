import { Directive, OnInit } from '@angular/core';
import { MAT_DATE_FORMATS } from '@angular/material/core';

export const FORMAT = {
    parse: {
        dateInput: 'DD-MMM-YYYY',
    },
    display: {
        dateInput: 'DD-MMM-YYYY',
    },
};

@Directive({
  selector: '[appDateformat]',
  providers: [
    { provide: MAT_DATE_FORMATS, useValue: FORMAT },
],
})
export class DateformatDirective {

}
